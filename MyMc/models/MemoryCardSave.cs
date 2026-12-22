namespace MyMc.Models;

public sealed class MemoryCardSave
{
    public MemoryCardSave()
    {
    }

    public string DirectoryName { get; set; } = "";
    public string Title { get; set; } = "";
    public DateTimeOffset CreationTime { get; set; }
    public DateTimeOffset ModifiedTime { get; set; }
    public MemoryCardSaveIcon? Icon { get; set; }
    public List<MemoryCardSaveFile> Files { get; set; } = [];
    public string Manifest { get; set; } = "";
}
