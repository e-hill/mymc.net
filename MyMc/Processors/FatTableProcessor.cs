using MyMc.Models;

namespace MyMc.Processors;

public interface IFatTableProcessor
{
    FatTableData ReadData(Stream stream, IndirectFatTableData indirectFatTableData, SuperblockData superblockData);
    void WriteData(Stream stream, FatTableData fatTableData, IndirectFatTableData indirectFatTableData, SuperblockData superblockData);
}

public class FatTableProcessor : IFatTableProcessor
{
    private const uint NextClusterFlag = 0x8000_0000u;
    private const uint NextClusterMask = 0x7FFF_FFFFu;

    public FatTableData ReadData(Stream stream, IndirectFatTableData indirectFatTableData, SuperblockData superblockData)
    {
        var fatTableData = new FatTableData();
        uint index = 0;

        ClusterEntryReader.ReadEntries(
            stream,
            indirectFatTableData.FATClusters,
            superblockData,
            rawEntry =>
            {
                FatTableEntry fte;

                if (rawEntry == uint.MaxValue) fte = new FatTableEntry { Flag = FatTableFlag.LAST_CLUSTER };
                else if ((rawEntry & NextClusterFlag) == 0) fte = new FatTableEntry { Flag = FatTableFlag.FREE };
                else fte = new FatTableEntry
                {
                    Flag = FatTableFlag.NEXT_CLUSTER,
                    NextCluster = rawEntry & NextClusterMask
                };

                fatTableData.Entries.Add(index, fte);
                index++;

                return true;
            });

        return fatTableData;
    }

    public void WriteData(Stream stream, FatTableData fatTableData, IndirectFatTableData indirectFatTableData, SuperblockData superblockData)
    {
    }
}
