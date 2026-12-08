using System.Text;

namespace MyMc.Models;

public sealed class MemoryCard
{
    public MemoryCard()
    {
        Storage = new MemoryCardStorageStatistics(0, 0, 0, 0, 0, 0);
    }

    internal MemoryCard(MemoryCardStorageStatistics storage)
    {
        Storage = storage;
    }

    public List<MemoryCardSave> Saves { get; set; } = [];
    public MemoryCardStorageStatistics Storage { get; }

    public override string ToString()
    {
        StringBuilder builder = new();
        builder.Append($"Memory card: {Saves.Count} saves, {Saves.Sum(x => x.Files.Count)} files; ");
        builder.Append($"{Storage.UsedBytes:N0} of {Storage.TotalBytes:N0} logical bytes used ");
        builder.Append($"({Storage.FreeBytes:N0} free).");
        return builder.ToString();
    }

}
