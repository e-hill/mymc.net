using MyMc.Models;

namespace MyMc.Processors;

public interface IBackupBlock1Processor
{
    BackupBlockData ReadData(Stream stream);
    void WriteData(Stream stream, BackupBlockData backupBlockData);
}

public class BackupBlock1Processor : IBackupBlock1Processor
{
    public BackupBlockData ReadData(Stream stream)
    {
        return new BackupBlockData();
    }

    public void WriteData(Stream stream, BackupBlockData backupBlockData)
    {
    }
}
