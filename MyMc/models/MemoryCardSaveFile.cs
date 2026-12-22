namespace MyMc.Models;

public sealed class MemoryCardSaveFile
{
    public MemoryCardSaveFile()
    {
    }

    internal MemoryCardSaveFile(
        string name,
        string relativePath,
        uint length,
        DateTimeOffset creationTime,
        DateTimeOffset modifiedTime,
        byte[] data,
        string manifest)
    {
        Name = name;
        RelativePath = relativePath;
        Length = length;
        CreationTime = creationTime;
        ModifiedTime = modifiedTime;
        Data = new ReadOnlyMemory<byte>(data);
        Manifest = manifest;
    }

    public string Name { get; set; } = "";
    public string RelativePath { get; set; } = "";
    public uint Length { get; set; }
    public DateTimeOffset CreationTime { get; set; }
    public DateTimeOffset ModifiedTime { get; set; }
    public ReadOnlyMemory<byte> Data { get; set; }
    public string Manifest { get; set; } = "";
}
