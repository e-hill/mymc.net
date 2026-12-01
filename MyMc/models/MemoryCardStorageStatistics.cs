namespace MyMc.Models;

public sealed class MemoryCardStorageStatistics
{
    internal MemoryCardStorageStatistics(
        uint totalClusters,
        uint usedClusters,
        uint freeClusters,
        long totalBytes,
        long usedBytes,
        long freeBytes)
    {
        TotalClusters = totalClusters;
        UsedClusters = usedClusters;
        FreeClusters = freeClusters;
        TotalBytes = totalBytes;
        UsedBytes = usedBytes;
        FreeBytes = freeBytes;
    }

    public uint TotalClusters { get; }
    public uint UsedClusters { get; }
    public uint FreeClusters { get; }
    public long TotalBytes { get; }
    public long UsedBytes { get; }
    public long FreeBytes { get; }
}
