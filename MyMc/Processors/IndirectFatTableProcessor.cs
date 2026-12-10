using MyMc.Extensions;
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

        foreach (var ifc in superblockData.IndirectFATClusters.Where(x => x > 0))
        {
            stream.Seek(ifc * superblockData.ClusterLengthInBytes, SeekOrigin.Begin);

            while (true)
            {
                var buffer = stream.ReadWord();
                var fc = BitConverter.ToUInt32(buffer);
                if (fc == 0xFFFFFFFF) break;
                indirectFatTableData.FATClusters.Add(fc);
            }
        }

        return indirectFatTableData;
    }

    public void WriteData(Stream stream, IndirectFatTableData indirectFatTableData, SuperblockData superblockData)
    {
    }
}
