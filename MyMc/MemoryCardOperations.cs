using MyMc.Models;
using MyMc.Services;

namespace MyMc;

public class MemoryCardOperations
{
    public static MemoryCard Read(FileStream fs)
    {
        VerifyHostArchitecture();

        var memoryCardData = new MemoryCardData();
        var processManagerService = new ProcessManagerService(memoryCardData);

        while (true)
        {
            var processor = processManagerService.GetProcessor();
            if (processor == null) break;
            processor.ReadData(fs);
        }

        return new MemoryCard(memoryCardData);
    }

    private static void VerifyHostArchitecture()
    {
        if (!BitConverter.IsLittleEndian)
            throw new NotSupportedException("This program requires a little-endian CPU.");
    }
}
