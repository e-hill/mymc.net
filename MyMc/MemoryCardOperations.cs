using MyMc.Models;
using MyMc.Mappers;
using MyMc.Services;
using MyMc.Processors;

namespace MyMc;

public class MemoryCardOperations
{
    public static MemoryCard Read(FileStream inStream)
    {
        VerifyHostArchitecture();
        return MemoryCardMapper.Map(ReadData(inStream));
    }

    public static MemoryCard AddOrUpdateSaveFile(FileStream inStream, FileStream outStream, MemoryCardSave save)
    {
        VerifyHostArchitecture();

        if (outStream.Length > 0) throw new InvalidOperationException("Cannot write to file that already contains data.");

        var memoryCardData = ReadData(inStream);

        var acProcessor = new AllocatableClustersProcessor(memoryCardData.AllocatableClusters, memoryCardData.FatTable, memoryCardData.Superblock);
        acProcessor.AddOrUpdateDirectory(new DirectoryEntry());

        var fatProcessor = new FatTableProcessor(memoryCardData.FatTable, memoryCardData.IndirectFatTable, memoryCardData.Superblock);
        fatProcessor.ReadData(inStream);

        var infatProcessor = new IndirectFatTableProcessor(memoryCardData.IndirectFatTable, memoryCardData.Superblock);
        infatProcessor.ReadData(inStream);

        return WriteData(outStream, memoryCardData);
    }

    public static MemoryCard Write(Stream inStream, Stream outStream)
    {
        var memoryCardData = ReadData(inStream);
        return WriteData(outStream, memoryCardData);
    }

    private static MemoryCardData ReadData(Stream stream)
    {
        stream.Seek(0, SeekOrigin.Begin);

        var memoryCardData = new MemoryCardData();
        var processManagerService = new ProcessManagerService(memoryCardData);

        while (true)
        {
            var processor = processManagerService.GetProcessor();
            if (processor == null) break;
            processor.ReadData(stream);
        }

        return memoryCardData;
    }

    private static MemoryCard WriteData(Stream outStream, MemoryCardData memoryCardData)
    {
        outStream.Seek(0, SeekOrigin.Begin);

        var processManagerService = new ProcessManagerService(memoryCardData);

        while (true)
        {
            var processor = processManagerService.GetProcessor();
            if (processor == null) break;
            processor.WriteData(outStream);
        }

        outStream.Flush();

        return MemoryCardMapper.Map(ReadData(outStream));
    }

    private static void VerifyHostArchitecture()
    {
        if (!BitConverter.IsLittleEndian)
            throw new NotSupportedException("This program requires a little-endian CPU.");
    }
}
