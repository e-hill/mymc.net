using MyMc.Models;

namespace MyMc.Processors;

public class BackupBlock1Processor(BackupBlockData backupBlockData) : IProcessor
{
    private readonly BackupBlockData _backupBlockData = backupBlockData;

    public void ReadData(Stream stream)
    {
    }

    public void WriteData(Stream stream)
    {
    }
}
