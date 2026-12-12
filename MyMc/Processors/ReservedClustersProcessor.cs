using MyMc.Models;

namespace MyMc.Processors;

public interface IReservedClustersProcessor
{
    ReservedClustersData ReadData(Stream stream);
    void WriteData(Stream stream, ReservedClustersData reservedClustersData);
}

public class ReservedClustersProcessor : IReservedClustersProcessor
{
    public ReservedClustersData ReadData(Stream stream)
    {
        return new ReservedClustersData();
    }

    public void WriteData(Stream stream, ReservedClustersData reservedClustersData)
    {
    }
}
