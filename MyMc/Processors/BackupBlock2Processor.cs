using MyMc.Models;

namespace MyMc.Processors;

public interface IBackupBlock2Processor
{
    BackupBlockData ReadData(Stream stream);
    void WriteData(Stream stream, BackupBlockData backupBlockData);
}

public class BackupBlock2Processor : IBackupBlock2Processor
{
    public BackupBlockData ReadData(Stream stream)
    {
        return new BackupBlockData();
    }

    public void WriteData(Stream stream, BackupBlockData backupBlockData)
    {
    }
}
