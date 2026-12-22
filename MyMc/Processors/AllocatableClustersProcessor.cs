using System.Buffers.Binary;
using MyMc.Extensions;
using MyMc.Models;
using MyMc.Models.Flags;
using MyMc.SubProcessors;

namespace MyMc.Processors;

public interface IAllocatableClustersProcessor
{
    AllocatableClustersData ReadData(Stream stream, FatTableData fatTableData, SuperblockData superblockData);
    void WriteData(Stream stream, AllocatableClustersData allocatableClustersData, FatTableData fatTableData, SuperblockData superblockData);
    void AddOrUpdateDirectory(AllocatableClustersData allocatableClustersData, DirectoryEntry directoryEntry);
}

public class AllocatableClustersProcessor : IAllocatableClustersProcessor
{
    public AllocatableClustersData ReadData(
        Stream stream,
        FatTableData fatTableData,
        SuperblockData superblockData)
    {
        var allocatableClustersData = new AllocatableClustersData();

        uint currentCluster = 0;
        while (currentCluster != uint.MaxValue)
        {
            for (int i = 0; i < superblockData.PagesPerCluster; i++)
            {
                ReadEntry(stream, currentCluster, i, allocatableClustersData, superblockData);
            }

            var fat = fatTableData.Entries[currentCluster];
            currentCluster = fat.Flag == FatTableFlag.NEXT_CLUSTER ? fat.NextCluster : uint.MaxValue;
        }

        ReadDirectories(stream, allocatableClustersData.Directories, fatTableData, superblockData);

        return allocatableClustersData;
    }

    private void ReadClusterEntries(Stream stream, IEnumerable<uint> clusters, AllocatableClustersData allocatableClustersData, SuperblockData superblockData)
    {
        Span<byte> clusterBuffer = stackalloc byte[superblockData.ClusterLengthInBytes];

        foreach (var cluster in clusters)
        {
            stream.Seek(cluster * superblockData.ClusterLengthInBytes, SeekOrigin.Begin);
            stream.ReadExactly(clusterBuffer);

            for (int pageIndex = 0; pageIndex < superblockData.PagesPerCluster; pageIndex++)
            {
                var pageBuffer = clusterBuffer.Slice(
                    pageIndex * superblockData.PageLengthInBytes,
                    superblockData.PageLengthInBytes);

                var directoryEntryBuffer = pageBuffer[..512];

                var mode = (DirectoryEntryMode)BinaryPrimitives.ReadUInt32LittleEndian(directoryEntryBuffer[..4]);
                if (mode == DirectoryEntryMode.INVALID) return;
                else if (mode.HasFlag(DirectoryEntryMode.DF_DIRECTORY))
                {
                    var directoryBuffer = new byte[512];
                    stream.ReadExactly(directoryBuffer);

                    var directoryEntry = EntrySubProcessor.ReadDirectory(directoryBuffer);
                    allocatableClustersData.Directories.Add(directoryEntry);
                }
            }
        }
    }

    public void WriteData(
        Stream stream,
        AllocatableClustersData allocatableClustersData,
        FatTableData fatTableData,
        SuperblockData superblockData)
    {
    }

    public void AddOrUpdateDirectory(AllocatableClustersData allocatableClustersData, DirectoryEntry directoryEntry)
    {
        var directories = allocatableClustersData.Directories;
        var current = directories.FirstOrDefault(x => x.Name == directoryEntry.Name);

        if (current == null)
        {
            directories.Add(directoryEntry);
        }
        else
        {
            current.Files = directoryEntry.Files;
        }
    }

    private static void ReadDirectories(
        Stream stream,
        List<DirectoryEntry> directories,
        FatTableData fatTableData,
        SuperblockData superblockData)
    {
        foreach (var dir in directories)
        {
            if (dir.Name == "." || dir.Name == "..") continue;
            var currentCluster = dir.Cluster;
            while (currentCluster != uint.MaxValue)
            {
                for (int i = 0; i < superblockData.PagesPerCluster; i++)
                {
                    ReadEntry(stream, currentCluster, i, dir, fatTableData, superblockData);
                }

                var fat = fatTableData.Entries[currentCluster];
                currentCluster = fat.Flag == FatTableFlag.NEXT_CLUSTER ? fat.NextCluster : uint.MaxValue;
            }
        }
    }

    private static void ReadEntry(
        Stream stream,
        uint cluster,
        int page,
        AllocatableClustersData allocatableClustersData,
        SuperblockData superblockData)
    {
        var clusterOffset = (superblockData.AllocOffset + cluster) * superblockData.ClusterLengthInBytes;
        var pageOffset = superblockData.PageLengthInBytes * page;
        var position = clusterOffset + pageOffset;

        stream.Seek(position, SeekOrigin.Begin);

        var mode = ReadMode(stream);

        if (mode == DirectoryEntryMode.INVALID) return;
        else if (mode.HasFlag(DirectoryEntryMode.DF_DIRECTORY))
        {
            var directoryBuffer = new byte[512];
            stream.ReadExactly(directoryBuffer);

            var directoryEntry = EntrySubProcessor.ReadDirectory(directoryBuffer);
            allocatableClustersData.Directories.Add(directoryEntry);
        }
    }

    private static void ReadEntry(
        Stream stream,
        uint cluster,
        int page,
        DirectoryEntry directory,
        FatTableData fatTableData,
        SuperblockData superblockData)
    {
        var clusterOffset = (superblockData.AllocOffset + cluster) * superblockData.ClusterLengthInBytes;
        var pageOffset = superblockData.PageLengthInBytes * page;
        var position = clusterOffset + pageOffset;

        stream.Seek(position, SeekOrigin.Begin);

        var mode = ReadMode(stream);

        if (mode == DirectoryEntryMode.INVALID) return;
        else if (mode.HasFlag(DirectoryEntryMode.DF_DIRECTORY))
        {
            var directoryBuffer = new byte[512];
            stream.ReadExactly(directoryBuffer);

            var directoryEntry = EntrySubProcessor.ReadDirectory(directoryBuffer);
            if (directoryEntry.Name != "." && directoryEntry.Name != "..")
                throw new InvalidOperationException("Unable to read memory card save with nested directories.");
        }
        else
        {
            var fileBuffer = new byte[512];
            stream.ReadExactly(fileBuffer);

            var fileEntry = EntrySubProcessor.ReadFile(fileBuffer);
            var fileCluster = fileEntry.Cluster;

            while (fileCluster != uint.MaxValue)
            {
                var fileClusterOffset = (superblockData.AllocOffset + fileCluster) * superblockData.ClusterLengthInBytes;
                stream.Seek(fileClusterOffset, SeekOrigin.Begin);

                for (int i = 0; i < superblockData.PagesPerCluster; i++)
                {
                    Span<byte> buffer = new byte[superblockData.PageDataLengthInBytes];
                    stream.ReadExactly(buffer);
                    fileEntry.Data.AddRange(buffer);
                    stream.Seek(superblockData.PageSpareAreaLengthInBytes, SeekOrigin.Current);
                }

                var fat = fatTableData.Entries[fileCluster];
                fileCluster = fat.Flag == FatTableFlag.NEXT_CLUSTER ? fat.NextCluster : uint.MaxValue;
            }

            int eofIndex = fileEntry.Data.FindLastIndex(b => b != 0xFF) + 1;
            fileEntry.Data.RemoveRange(eofIndex, fileEntry.Data.Count - eofIndex);
            directory.Files.Add(fileEntry);
        }
    }

    private static DirectoryEntryMode ReadMode(Stream stream)
    {
        var modeBuffer = stream.ReadWord();
        return (DirectoryEntryMode)BitConverter.ToUInt32(modeBuffer);
    }
}
