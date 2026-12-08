using AutoMapper;
using MyMc.Models;

namespace MyMc.Mappers;

internal static class MemoryCardMapper
{
    private static readonly IMapper Mapper = new MapperConfiguration(configuration =>
        configuration.CreateMap<MemoryCardData, MemoryCard>()
            .ConstructUsing(data => new MemoryCard(CreateStorageStatistics(data)))
            .ForMember(
                memoryCard => memoryCard.Saves,
                options => options.MapFrom(data => data.AllocatableClusters.Directories
                    .Where(directory => directory.Name != "." && directory.Name != "..")
                    .Select(directory => new MemoryCardSave(directory))
                    .ToList()))
            .ForMember(memoryCard => memoryCard.Storage, options => options.Ignore()))
        .CreateMapper();

    public static MemoryCard Map(MemoryCardData data) => Mapper.Map<MemoryCard>(data);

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