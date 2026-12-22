using MyMc.Mappers;
using MyMc.Models;
using MyMc.Processors;
using MyMc.Services;

namespace MyMc;

public interface IMemoryCardOperations
{
    MemoryCard Read(string path);
    MemoryCardSave ReadDirectory(string directoryPath);
    MemoryCard AddOrUpdateSaveFile(FileStream inStream, FileStream outStream, MemoryCardSave save);
    MemoryCard Write(Stream inStream, Stream outStream);
}

internal sealed class MemoryCardOperations(
    MemoryCardMapper memoryCardMapper,
    IProcessManagerService processManagerService,
    IAllocatableClustersProcessor allocatableClustersProcessor,
    IFatTableProcessor fatTableProcessor,
    IIndirectFatTableProcessor indirectFatTableProcessor) : IMemoryCardOperations
{
    public MemoryCard Read(string path)
    {
        VerifyHostArchitecture();

        using var inStream = File.OpenRead(path);
        return memoryCardMapper.Map(ReadData(inStream));
    }

    public MemoryCardSave ReadDirectory(string directoryPath)
    {
        var save = new MemoryCardSave();

        var files = Directory.EnumerateFiles(directoryPath).Select(path => new FileInfo(path)).ToList();
        var iconSysEntry = files.FirstOrDefault(x => x.Name == IconSys.FileName);
        if (iconSysEntry != null)
        {
            var iconSys = IconSysProcessor.ReadData(File.ReadAllBytes(iconSysEntry.FullName));
            var iconFileEntry = files.FirstOrDefault(x => x.Name == iconSys.IconFileNormal);
            if (iconFileEntry != null)
            {
                var iconFile = IconFileProcessor.ReadData(File.ReadAllBytes(iconFileEntry.FullName));
                save.Title = string.Join(
                    Environment.NewLine,
                    new[] { iconSys.Title.Part1, iconSys.Title.Part2 }
                        .Where(part => !string.IsNullOrWhiteSpace(part)));
                save.Icon = MemoryCardSaveIconMapper.Map(iconFile, iconSys);
            }
        }

        return save;
    }

    public MemoryCard AddOrUpdateSaveFile(FileStream inStream, FileStream outStream, MemoryCardSave save)
    {
        VerifyHostArchitecture();

        if (outStream.Length > 0) throw new InvalidOperationException("Cannot write to file that already contains data.");

        var memoryCardData = ReadData(inStream);

        allocatableClustersProcessor.AddOrUpdateDirectory(memoryCardData.AllocatableClusters, new DirectoryEntry());
        memoryCardData.FatTable = fatTableProcessor.ReadData(inStream, memoryCardData.IndirectFatTable, memoryCardData.Superblock);
        memoryCardData.IndirectFatTable = indirectFatTableProcessor.ReadData(inStream, memoryCardData.Superblock);

        return WriteData(outStream, memoryCardData);
    }

    public MemoryCard Write(Stream inStream, Stream outStream)
    {
        var memoryCardData = ReadData(inStream);
        return WriteData(outStream, memoryCardData);
    }

    private MemoryCardData ReadData(Stream stream)
    {
        stream.Seek(0, SeekOrigin.Begin);
        return processManagerService.ReadData(stream);
    }

    private MemoryCard WriteData(Stream outStream, MemoryCardData memoryCardData)
    {
        outStream.Seek(0, SeekOrigin.Begin);

        processManagerService.WriteData(outStream, memoryCardData);

        outStream.Flush();

        return memoryCardMapper.Map(ReadData(outStream));
    }

    private static void VerifyHostArchitecture()
    {
        if (!BitConverter.IsLittleEndian)
            throw new NotSupportedException("This program requires a little-endian CPU.");
    }
}
