namespace MyMc.Models;

public sealed class MemoryCardSaveFile
{
    internal MemoryCardSaveFile(
        string name,
        string relativePath,
        uint length,
        DateTimeOffset creationTime,
        DateTimeOffset modifiedTime,
        byte[] data)
    {
        Name = name;
        RelativePath = relativePath;
        Length = length;
        CreationTime = creationTime;
        ModifiedTime = modifiedTime;
        Data = new ReadOnlyMemory<byte>(data);
    }

    public string Name { get; }
    public string RelativePath { get; }
    public uint Length { get; }
    public DateTimeOffset CreationTime { get; }
    public DateTimeOffset ModifiedTime { get; }
    public ReadOnlyMemory<byte> Data { get; }
}
