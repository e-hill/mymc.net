using Mapster;
using MyMc.Models;

namespace MyMc.Mappers;

internal sealed class MemoryCardMapper
{
    private readonly TypeAdapterConfig _configuration;

    public MemoryCardMapper(MemoryCardSaveMapper memoryCardSaveMapper)
    {
        _configuration = new TypeAdapterConfig();
        _configuration.NewConfig<MemoryCardData, MemoryCard>()
            .ConstructUsing(data => new MemoryCard(CreateStorageStatistics(data)))
            .Map(
                memoryCard => memoryCard.Saves,
                data => data.AllocatableClusters.Directories
                    .Where(directory => directory.Name != "." && directory.Name != "..")
                    .Select(directory => memoryCardSaveMapper.Map(directory))
                    .ToList())
            .Ignore(memoryCard => memoryCard.Storage);
    }

    public MemoryCard Map(MemoryCardData data) => data.Adapt<MemoryCard>(_configuration);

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