using System.Buffers.Binary;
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

        Span<byte> clusterBuffer = stackalloc byte[superblockData.ClusterLengthInBytes];

        foreach (var fc in indirectFatTableData.FATClusters)
        {
            stream.Seek(fc * superblockData.ClusterLengthInBytes, SeekOrigin.Begin);
            stream.ReadExactly(clusterBuffer);

            for (int i = 0; i < superblockData.PagesPerCluster; i++)
            {
                var pageBuffer = clusterBuffer.Slice(i * superblockData.PageLengthInBytes, superblockData.PageLengthInBytes);

                // loop through each entry on the page, skipping the spare area
                while (pageBuffer.Length > superblockData.PageSpareAreaLengthInBytes)
                {
                    var next = BinaryPrimitives.ReadInt32LittleEndian(pageBuffer[..4]);
                    var fte = next == -1 ? new FatTableEntry { Flag = FatTableFlag.LAST_CLUSTER }
                        : next < -1 ? new FatTableEntry { Flag = FatTableFlag.NEXT_CLUSTER, NextCluster = int.MaxValue + next + 1 }
                        : new FatTableEntry { Flag = FatTableFlag.FREE };

                    fatTableData.Entries.Add(index, fte);
                    index++;
                    pageBuffer = pageBuffer[4..];
                }
            }
        }

        return fatTableData;
    }

    public void WriteData(Stream stream, FatTableData fatTableData, IndirectFatTableData indirectFatTableData, SuperblockData superblockData)
    {
    }
}
