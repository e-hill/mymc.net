using System.Text;

namespace MyMc.Models;

public sealed class MemoryCard
{
    public MemoryCard()
    {
        Storage = new MemoryCardStorageStatistics(0, 0, 0, 0, 0, 0);
    }

    internal MemoryCard(MemoryCardData data)
    {
        Saves = data.AllocatableClusters.Directories
            .Where(directory => directory.Name != "." && directory.Name != "..")
            .Select(directory => new MemoryCardSave(directory))
            .ToList();
        Storage = CreateStorageStatistics(data);
    }

    public List<MemoryCardSave> Saves { get; set; } = [];
    public MemoryCardStorageStatistics Storage { get; }

    public override string ToString()
    {
        StringBuilder builder = new();
        builder.Append($"Memory card: {Saves.Count} saves, {Saves.Sum(x => x.Files.Count)} files; ");
        builder.Append($"{Storage.UsedBytes:N0} of {Storage.TotalBytes:N0} logical bytes used ");
        builder.Append($"({Storage.FreeBytes:N0} free).");
        return builder.ToString();
    }

    private static MemoryCardStorageStatistics CreateStorageStatistics(MemoryCardData data)
    {
        var clusterCapacity = Math.Min(data.Superblock.AllocEnd, (uint)data.FatTable.Entries.Count);
        var usedClusters = data.FatTable.Entries.Count(entry =>
            entry.Key >= 0 &&
            (uint)entry.Key < clusterCapacity &&
            entry.Value.Flag != FatTableFlag.FREE);
        var freeClusters = (int)clusterCapacity - usedClusters;
        var bytesPerCluster = (long)data.Superblock.PageDataLengthInBytes * data.Superblock.PagesPerCluster;

        return new MemoryCardStorageStatistics(
            (uint)clusterCapacity,
            (uint)usedClusters,
            (uint)freeClusters,
            clusterCapacity * bytesPerCluster,
            usedClusters * bytesPerCluster,
            freeClusters * bytesPerCluster);
    }
}
