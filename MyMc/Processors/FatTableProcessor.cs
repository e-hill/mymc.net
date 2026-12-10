using MyMc.Models;

namespace MyMc.Processors;

public interface IFatTableProcessor
{
    FatTableData ReadData(Stream stream, IndirectFatTableData indirectFatTableData, SuperblockData superblockData);
    void WriteData(Stream stream, FatTableData fatTableData, IndirectFatTableData indirectFatTableData, SuperblockData superblockData);
}

public class FatTableProcessor : IFatTableProcessor
{
    public FatTableData ReadData(Stream stream, IndirectFatTableData indirectFatTableData, SuperblockData superblockData)
    {
        var fatTableData = new FatTableData();
        var index = 0;

        foreach (var fc in indirectFatTableData.FATClusters)
        {
            stream.Seek(fc * superblockData.ClusterLengthInBytes, SeekOrigin.Begin);
            for (int i = 0; i < superblockData.PagesPerCluster; i++)
            {
                Span<byte> buffer = new byte[superblockData.PageLengthInBytes];
                stream.ReadExactly(buffer);

                // loop through each entry on the page, skipping the spare area
                for (int j = 0; j < buffer.Length - 16; j += ByteLengths.Word)
                {
                    var entry = buffer.Slice(j, ByteLengths.Word);
                    var next = BitConverter.ToInt32(entry);
                    var fte = next == -1 ? new FatTableEntry { Flag = FatTableFlag.LAST_CLUSTER }
                        : next < -1 ? new FatTableEntry { Flag = FatTableFlag.NEXT_CLUSTER, NextCluster = int.MaxValue + next + 1 }
                        : new FatTableEntry { Flag = FatTableFlag.FREE };

                    fatTableData.Entries.Add(index, fte);
                    index++;
                }
            }
        }

        return fatTableData;
    }

    public void WriteData(Stream stream, FatTableData fatTableData, IndirectFatTableData indirectFatTableData, SuperblockData superblockData)
    {
    }
}
