using Mapster;
using MyMc.Models;
using MyMc.Serializers;

namespace MyMc.Mappers;

internal static class MemoryCardSaveMapper
{
    private static readonly TypeAdapterConfig Configuration = new();

    static MemoryCardSaveMapper()
    {
        Configuration.NewConfig<DirectoryEntry, MemoryCardSave>()
            .Map(memoryCardSave => memoryCardSave.DirectoryName, directory => directory.Name)
            .Map(
                memoryCardSave => memoryCardSave.Title,
                directory => directory.IconSys == null
                    ? ""
                    : string.Join(
                        Environment.NewLine,
                        new[] { directory.IconSys.Title.Part1, directory.IconSys.Title.Part2 }
                            .Where(part => !string.IsNullOrWhiteSpace(part))))
            .Map(
                memoryCardSave => memoryCardSave.Icon,
                directory => directory.IconFile != null && directory.IconSys != null
                    ? MemoryCardSaveIconMapper.Map(directory.IconFile, directory.IconSys)
                    : null)
            .Map(
                memoryCardSave => memoryCardSave.Files,
                directory => directory.Name == "." || directory.Name == ".."
                    ? new List<MemoryCardSaveFile>()
                    : CreateFiles(directory).ToList())
            .Map(
                memoryCardSave => memoryCardSave.Manifest,
                directory => EntryManifestSerializer.SerializeDirectory(directory));
    }

    public static MemoryCardSave Map(DirectoryEntry directory) =>
        directory.Adapt<MemoryCardSave>(Configuration);

    public static DirectoryEntry Map(MemoryCardSave memoryCardSave)
    {
        var metadata = EntryManifestSerializer.DeserializeDirectory(memoryCardSave.Manifest);
        var directory = new DirectoryEntry
        {
            Name = string.IsNullOrEmpty(memoryCardSave.DirectoryName)
                ? metadata.Name
                : memoryCardSave.DirectoryName,
            Length = metadata.Length,
            CreationTime = memoryCardSave.CreationTime == default
                ? metadata.CreationTime
                : memoryCardSave.CreationTime,
            Cluster = metadata.Cluster,
            DirEntry = metadata.DirEntry,
            ModifiedTime = memoryCardSave.ModifiedTime == default
                ? metadata.ModifiedTime
                : memoryCardSave.ModifiedTime,
            Attribute = metadata.Attribute
        };

        foreach (var file in memoryCardSave.Files)
            directory.Files.Add(MemoryCardSaveFileMapper.Map(file));

        return directory;
    }

    private static IEnumerable<MemoryCardSaveFile> CreateFiles(DirectoryEntry directory, string parentPath = "")
    {
        var directoryPath = parentPath.Length == 0 ? directory.Name : $"{parentPath}/{directory.Name}";

        foreach (var file in directory.Files)
        {
            var dataLength = (int)Math.Min((uint)file.Data.Count, file.Length);
            var contents = file.Data.Take(dataLength).ToArray();
            yield return new MemoryCardSaveFile(
                file.Name,
                $"{directoryPath}/{file.Name}",
                file.Length,
                file.CreationTime,
                file.ModifiedTime,
                contents,
                EntryManifestSerializer.SerializeFile(file));
        }
    }
}