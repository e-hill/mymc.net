namespace MyMc.Models;

public class DirectoryEntry : Entry
{
    public List<FileEntry> Files { get; set; } = [];
}
