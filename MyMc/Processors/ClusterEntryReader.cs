using System.Buffers.Binary;
using MyMc.Models;

namespace MyMc.Processors;

internal static class ClusterEntryReader
{
    public static void ReadEntries(
        Stream stream,
        IEnumerable<uint> clusters,
        SuperblockData superblockData,
        Func<uint, bool> continueReading)
    {
        Span<byte> clusterBuffer = stackalloc byte[superblockData.ClusterLengthInBytes];

        foreach (var cluster in clusters)
        {
            stream.Seek(cluster * superblockData.ClusterLengthInBytes, SeekOrigin.Begin);
            stream.ReadExactly(clusterBuffer);

            for (int pageIndex = 0; pageIndex < superblockData.PagesPerCluster; pageIndex++)
            {
                var pageBuffer = clusterBuffer.Slice(
                    pageIndex * superblockData.PageLengthInBytes,
                    superblockData.PageLengthInBytes);

                while (pageBuffer.Length > superblockData.PageSpareAreaLengthInBytes)
                {
                    var entry = BinaryPrimitives.ReadUInt32LittleEndian(pageBuffer[..4]);
                    if (!continueReading(entry)) return;

                    pageBuffer = pageBuffer[4..];
                }
            }
        }
    }
}
