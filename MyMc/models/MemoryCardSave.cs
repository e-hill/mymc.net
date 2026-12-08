namespace MyMc.Models;

public sealed class MemoryCardSave
{
    public MemoryCardSave()
    {
    }

    internal MemoryCardSave(DirectoryEntry directory)
    {
        DirectoryName = directory.Name;
        Title = directory.IconSys == null
            ? ""
            : string.Join(Environment.NewLine, new[] { directory.IconSys.Title.Part1, directory.IconSys.Title.Part2 }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
        CreationTime = directory.CreationTime;
        ModifiedTime = directory.ModifiedTime;
        Icon = directory.IconFile != null && directory.IconSys != null
            ? new MemoryCardSaveIcon(directory.IconFile, directory.IconSys)
            : null;
        Files = directory.Name == "." || directory.Name == ".."
            ? []
            : CreateFiles(directory).ToList();
    }

    public string DirectoryName { get; set; } = "";
    public string Title { get; set; } = "";
    public DateTimeOffset CreationTime { get; set; }
    public DateTimeOffset ModifiedTime { get; set; }
    public MemoryCardSaveIcon? Icon { get; set; }
    public List<MemoryCardSaveFile> Files { get; set; } = [];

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
                contents);
        }

        foreach (var nestedDirectory in directory.Directories)
            foreach (var nestedFile in CreateFiles(nestedDirectory, directoryPath))
            {
                yield return nestedFile;
            }
    }
}
