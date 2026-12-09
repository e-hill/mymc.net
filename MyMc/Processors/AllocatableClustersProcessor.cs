using MyMc.Extensions;
using MyMc.Models;
using MyMc.Models.Flags;
using MyMc.SubProcessors;

namespace MyMc.Processors;

public class AllocatableClustersProcessor(AllocatableClustersData allocatableClustersData, FatTableData fatTableData, SuperblockData superblockData) : IProcessor
{
    private readonly AllocatableClustersData _allocatableClustersData = allocatableClustersData;
    private readonly FatTableData _fatTableData = fatTableData;
    private readonly SuperblockData _superblockData = superblockData;

    public void ReadData(Stream stream)
    {
        int currentCluster = 0;
        while (currentCluster >= 0)
        {
            for (int i = 0; i < _superblockData.PagesPerCluster; i++)
            {
                ReadEntry(stream, currentCluster, i);
            }

            var fat = _fatTableData.Entries[currentCluster];
            currentCluster = fat.Flag == FatTableFlag.NEXT_CLUSTER ? fat.NextCluster : -1;
        }

        ReadDirectories(stream, _allocatableClustersData.Directories);
    }

    public void WriteData(Stream stream)
    {
    }

    public void AddOrUpdateDirectory(DirectoryEntry directoryEntry)
    {
        var current = _allocatableClustersData.Directories.FirstOrDefault(x => x.Name == directoryEntry.Name);

        if (current == null)
        {
            _allocatableClustersData.Directories.Add(directoryEntry);
        }
        else
        {
            current.Files = directoryEntry.Files;
        }
    }

    private void ReadDirectories(Stream stream, List<DirectoryEntry> directories)
    {
        foreach (var dir in directories)
        {
            if (dir.Name == "." || dir.Name == "..") continue;
            var currentCluster = (int)dir.Cluster;
            while (currentCluster >= 0)
            {
                for (int i = 0; i < _superblockData.PagesPerCluster; i++)
                {
                    ReadEntry(stream, currentCluster, i, dir);
                }

                var fat = _fatTableData.Entries[currentCluster];
                currentCluster = fat.Flag == FatTableFlag.NEXT_CLUSTER ? fat.NextCluster : -1;
            }
        }
    }

    private void ReadEntry(Stream stream, int cluster, int page)
    {
        var clusterOffset = (_superblockData.AllocOffset + cluster) * _superblockData.ClusterLengthInBytes;
        var pageOffset = _superblockData.PageLengthInBytes * page;
        var position = clusterOffset + pageOffset;

        stream.Seek(position, SeekOrigin.Begin);

        var mode = ReadMode(stream);

        if (mode == DirectoryEntryMode.INVALID) return;
        else if (mode.HasFlag(DirectoryEntryMode.DF_DIRECTORY))
        {
            var directoryEntry = EntrySubProcessor.ReadDirectory(stream);
            _allocatableClustersData.Directories.Add(directoryEntry);
        }
    }

    private void ReadEntry(Stream stream, int cluster, int page, DirectoryEntry directory)
    {
        var clusterOffset = (_superblockData.AllocOffset + cluster) * _superblockData.ClusterLengthInBytes;
        var pageOffset = _superblockData.PageLengthInBytes * page;
        var position = clusterOffset + pageOffset;

        stream.Seek(position, SeekOrigin.Begin);

        var mode = ReadMode(stream);

        if (mode == DirectoryEntryMode.INVALID) return;
        else if (mode.HasFlag(DirectoryEntryMode.DF_DIRECTORY))
        {
            var directoryEntry = EntrySubProcessor.ReadDirectory(stream);
            if (directoryEntry.Name != "." && directoryEntry.Name != "..")
                throw new InvalidOperationException("Unable to read memory card save with nested directories.");
        }
        else
        {
            var fileEntry = EntrySubProcessor.ReadFile(stream);
            var fileCluster = (int)fileEntry.Cluster;

            while (fileCluster >= 0)
            {
                var fileClusterOffset = (_superblockData.AllocOffset + fileCluster) * _superblockData.ClusterLengthInBytes;
                stream.Seek(fileClusterOffset, SeekOrigin.Begin);

                for (int i = 0; i < _superblockData.PagesPerCluster; i++)
                {
                    Span<byte> buffer = new byte[_superblockData.PageDataLengthInBytes];
                    stream.ReadExactly(buffer);
                    fileEntry.Data.AddRange(buffer);
                    stream.Seek(_superblockData.PageSpareAreaLengthInBytes, SeekOrigin.Current);
                }

                var fat = _fatTableData.Entries[fileCluster];
                fileCluster = fat.Flag == FatTableFlag.NEXT_CLUSTER ? fat.NextCluster : -1;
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
