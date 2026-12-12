namespace MyMc.Models;

public class FatTableData
{
    public Dictionary<uint, FatTableEntry> Entries { get; set; } = [];

    public override string ToString()
    {
        return $"{Entries.Count} Entries";
    }
}

public class FatTableEntry
{
    public uint NextCluster { get; set; } = 0;

    public FatTableFlag Flag { get; set; } = FatTableFlag.FREE;

    public override string ToString()
    {
        return $"{NextCluster} {Flag}";
    }
}

public enum FatTableFlag
{
    FREE,
    NEXT_CLUSTER,
    LAST_CLUSTER
}

