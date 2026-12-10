using System.Buffers.Binary;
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

        Span<byte> clusterBuffer = stackalloc byte[superblockData.ClusterLengthInBytes];

        foreach (var ifc in superblockData.IndirectFATClusters.Where(x => x > 0))
        {
            stream.Seek(ifc * superblockData.ClusterLengthInBytes, SeekOrigin.Begin);
            stream.ReadExactly(clusterBuffer);

            for (int i = 0; i < superblockData.PagesPerCluster; i++)
            {
                var pageBuffer = clusterBuffer.Slice(i * superblockData.PageLengthInBytes, superblockData.PageLengthInBytes);
                while (pageBuffer.Length > superblockData.PageSpareAreaLengthInBytes)
                {
                    var fc = BinaryPrimitives.ReadUInt32LittleEndian(pageBuffer[..4]);
                    if (fc == uint.MaxValue) return indirectFatTableData;
                    indirectFatTableData.FATClusters.Add(fc);
                    pageBuffer = pageBuffer[4..];
                }
            }
        }

        return indirectFatTableData;
    }

    public void WriteData(Stream stream, IndirectFatTableData indirectFatTableData, SuperblockData superblockData)
    {
    }
}
