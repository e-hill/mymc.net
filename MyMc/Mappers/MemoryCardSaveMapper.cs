using Mapster;
using MyMc.Models;
using MyMc.Processors;
using MyMc.Serializers;

namespace MyMc.Mappers;

internal sealed class MemoryCardSaveMapper
{
    private readonly TypeAdapterConfig _configuration;

    public MemoryCardSaveMapper()
    {
        _configuration = new TypeAdapterConfig();
        _configuration.NewConfig<DirectoryEntry, MemoryCardSave>()
            .Map(memoryCardSave => memoryCardSave.DirectoryName, directory => directory.Name)
            .Map(
                memoryCardSave => memoryCardSave.Files,
                directory => directory.Name == "." || directory.Name == ".."
                    ? new List<MemoryCardSaveFile>()
                    : CreateFiles(directory).ToList())
            .Map(
                memoryCardSave => memoryCardSave.Manifest,
                directory => EntryManifestSerializer.SerializeDirectory(directory))
            .AfterMapping((source, dest) =>
            {
                // Process the files in the directory
                var iconSysEntry = source.Files.FirstOrDefault(x => x.Name == IconSys.FileName);
                if (iconSysEntry != null)
                {
                    var iconSys = IconSysProcessor.ReadData([.. iconSysEntry.Data]);
                    var iconFileEntry = source.Files.FirstOrDefault(x => x.Name == iconSys.IconFileNormal);
                    if (iconFileEntry != null)
                    {
                        var iconFile = IconFileProcessor.ReadData([.. iconFileEntry.Data]);
                        dest.Title = string.Join(
                            Environment.NewLine,
                            new[] { iconSys.Title.Part1, iconSys.Title.Part2 }
                                .Where(part => !string.IsNullOrWhiteSpace(part)));
                        dest.Icon = MemoryCardSaveIconMapper.Map(iconFile, iconSys);
                    }
                }
            });
    }

    public MemoryCardSave Map(DirectoryEntry directory) =>
        directory.Adapt<MemoryCardSave>(_configuration);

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