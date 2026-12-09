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

        foreach (var nestedDirectory in directory.Directories)
            foreach (var nestedFile in CreateFiles(nestedDirectory, directoryPath))
            {
                yield return nestedFile;
            }
    }
}