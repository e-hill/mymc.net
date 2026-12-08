using MyMc.Models;
using MyMc.Mappers;
using MyMc.Services;

namespace MyMc;

public class MemoryCardOperations
{
    public static MemoryCard Read(FileStream inStream)
    {
        VerifyHostArchitecture();
        return MemoryCardMapper.Map(ReadData(inStream));
    }

    public static MemoryCard Write(FileStream outStream, MemoryCard memoryCard)
    {
        VerifyHostArchitecture();

        if (outStream.Length > 0) throw new InvalidOperationException("Cannot write to file that already contains data.");

        outStream.Seek(0, SeekOrigin.Begin);

        var memoryCardData = new MemoryCardData();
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

    private static MemoryCardData ReadData(FileStream fs)
    {
        fs.Seek(0, SeekOrigin.Begin);

        var memoryCardData = new MemoryCardData();
        var processManagerService = new ProcessManagerService(memoryCardData);

        while (true)
        {
            var processor = processManagerService.GetProcessor();
            if (processor == null) break;
            processor.ReadData(fs);
        }

        return memoryCardData;
    }

    private static void VerifyHostArchitecture()
    {
        if (!BitConverter.IsLittleEndian)
            throw new NotSupportedException("This program requires a little-endian CPU.");
    }
}
