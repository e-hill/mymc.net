using MyMc.Models;
using MyMc.Serializers;

namespace MyMc.Mappers;

internal static class MemoryCardSaveFileMapper
{
    internal static FileEntry Map(MemoryCardSaveFile memoryCardSaveFile)
    {
        var metadata = EntryManifestSerializer.DeserializeFile(memoryCardSaveFile.Manifest);

        return new FileEntry
        {
            Name = string.IsNullOrEmpty(memoryCardSaveFile.Name)
                ? metadata.Name
                : memoryCardSaveFile.Name,
            Length = memoryCardSaveFile.Length,
            CreationTime = memoryCardSaveFile.CreationTime == default
                ? metadata.CreationTime
                : memoryCardSaveFile.CreationTime,
            Cluster = metadata.Cluster,
            DirEntry = metadata.DirEntry,
            ModifiedTime = memoryCardSaveFile.ModifiedTime == default
                ? metadata.ModifiedTime
                : memoryCardSaveFile.ModifiedTime,
            Attribute = metadata.Attribute,
            Data = memoryCardSaveFile.Data.ToArray().ToList()
        };
    }
}
