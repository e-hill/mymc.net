namespace MyMc.Models;

internal sealed class MemoryCardData
{
    public SuperblockData Superblock { get; set; } = new();
    public IndirectFatTableData IndirectFatTable { get; set; } = new();
    public FatTableData FatTable { get; set; } = new();
    public AllocatableClustersData AllocatableClusters { get; set; } = new();
    public ReservedClustersData ReservedClusters { get; set; } = new();
    public BackupBlockData BackupBlock2 { get; set; } = new();
    public BackupBlockData BackupBlock1 { get; set; } = new();
}
