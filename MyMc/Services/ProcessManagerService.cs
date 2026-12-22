using MyMc.Models;
using MyMc.Processors;

namespace MyMc.Services;

internal interface IProcessManagerService
{
    MemoryCardData ReadData(Stream stream);
    void WriteData(Stream stream, MemoryCardData memoryCardData);
}

internal sealed class ProcessManagerService(
    ISuperblockProcessor superblockProcessor,
    IIndirectFatTableProcessor indirectFatTableProcessor,
    IFatTableProcessor fatTableProcessor,
    IAllocatableClustersProcessor allocatableClustersProcessor,
    IReservedClustersProcessor reservedClustersProcessor,
    IBackupBlock2Processor backupBlock2Processor,
    IBackupBlock1Processor backupBlock1Processor) : IProcessManagerService
{
    public MemoryCardData ReadData(Stream stream)
    {
        var memoryCardData = new MemoryCardData();

        memoryCardData.Superblock = superblockProcessor.ReadData(stream);
        memoryCardData.IndirectFatTable = indirectFatTableProcessor.ReadData(stream, memoryCardData.Superblock);
        memoryCardData.FatTable = fatTableProcessor.ReadData(stream, memoryCardData.IndirectFatTable, memoryCardData.Superblock);
        memoryCardData.AllocatableClusters = allocatableClustersProcessor.ReadData(stream, memoryCardData.FatTable, memoryCardData.Superblock);
        memoryCardData.ReservedClusters = reservedClustersProcessor.ReadData(stream);
        memoryCardData.BackupBlock2 = backupBlock2Processor.ReadData(stream);
        memoryCardData.BackupBlock1 = backupBlock1Processor.ReadData(stream);

        return memoryCardData;
    }

    public void WriteData(Stream stream, MemoryCardData memoryCardData)
    {
        superblockProcessor.WriteData(stream, memoryCardData.Superblock);
        indirectFatTableProcessor.WriteData(stream, memoryCardData.IndirectFatTable, memoryCardData.Superblock);
        fatTableProcessor.WriteData(stream, memoryCardData.FatTable, memoryCardData.IndirectFatTable, memoryCardData.Superblock);
        allocatableClustersProcessor.WriteData(stream, memoryCardData.AllocatableClusters, memoryCardData.FatTable, memoryCardData.Superblock);
        reservedClustersProcessor.WriteData(stream, memoryCardData.ReservedClusters);
        backupBlock2Processor.WriteData(stream, memoryCardData.BackupBlock2);
        backupBlock1Processor.WriteData(stream, memoryCardData.BackupBlock1);
    }
}
