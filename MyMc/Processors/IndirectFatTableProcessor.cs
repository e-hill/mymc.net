using MyMc.Models;

namespace MyMc.Processors;

public interface IIndirectFatTableProcessor
{
    IndirectFatTableData ReadData(Stream stream, SuperblockData superblockData);
    void WriteData(Stream stream, IndirectFatTableData indirectFatTableData, SuperblockData superblockData);
}

public class IndirectFatTableProcessor : IIndirectFatTableProcessor
{
    public IndirectFatTableData ReadData(Stream stream, SuperblockData superblockData)
    {
        var indirectFatTableData = new IndirectFatTableData();

        ClusterEntryReader.ReadEntries(
            stream,
            superblockData.IndirectFATClusters.Where(x => x > 0),
            superblockData,
            entry =>
            {
                if (entry == uint.MaxValue) return false;
                indirectFatTableData.FATClusters.Add(entry);
                return true;
            });

        return indirectFatTableData;
    }

    public void WriteData(Stream stream, IndirectFatTableData indirectFatTableData, SuperblockData superblockData)
    {
    }
}
