using System.Text;
using MyMc.Extensions;
using MyMc.Models;
using MyMc.Models.Flags;

namespace MyMc.Processors;

public interface ISuperblockProcessor
{
    SuperblockData ReadData(Stream stream);
    void WriteData(Stream stream, SuperblockData superblockData);
}

public class SuperblockProcessor : ISuperblockProcessor
{
    public SuperblockData ReadData(Stream stream)
    {
        var superblockData = new SuperblockData();

        superblockData.Magic = ReadMagicString(stream);
        superblockData.Version = ReadVersion(stream);
        superblockData.PageDataLengthInBytes = ReadPageLength(stream);
        superblockData.PagesPerCluster = ReadPagesPerCluster(stream);
        superblockData.PagesPerBlock = ReadPagesPerBlock(stream);

        // advance past unused bytes
        stream.Seek(ByteLengths.Half, SeekOrigin.Current);

        superblockData.TotalClusters = ReadClustersPerCard(stream);
        superblockData.AllocOffset = ReadAllocOffset(stream);
        superblockData.AllocEnd = ReadAllocEnd(stream);
        superblockData.RootDirCluster = ReadRootDirCluster(stream);
        superblockData.BackupBlock1 = ReadBackupBlock1(stream);
        superblockData.BackupBlock2 = ReadBackupBlock2(stream);

        // advance past additional unused bytes
        stream.Seek(8, SeekOrigin.Current);

        superblockData.IndirectFATClusters = [.. ReadIfcList(stream)];
        superblockData.BadBlockList = [.. ReadBadBlockList(stream)];
        superblockData.CardType = (byte)stream.ReadByte();
        superblockData.CardFlags = (MemoryCardFlags)stream.ReadByte();

        return superblockData;
    }

    public void WriteData(Stream stream, SuperblockData superblockData)
    {
        stream.Write(Encoding.ASCII.GetBytes(superblockData.Magic));
        stream.Write(Encoding.ASCII.GetBytes(superblockData.Version));
        stream.Write(BitConverter.GetBytes(superblockData.PageDataLengthInBytes));
        stream.Write(BitConverter.GetBytes(superblockData.PagesPerCluster));
        stream.Write(BitConverter.GetBytes(superblockData.PagesPerBlock));

        stream.WriteNullBytes(ByteLengths.Half);

        stream.Write(BitConverter.GetBytes(superblockData.TotalClusters));
        stream.Write(BitConverter.GetBytes(superblockData.AllocOffset));
        stream.Write(BitConverter.GetBytes(superblockData.AllocEnd));
        stream.Write(BitConverter.GetBytes(superblockData.RootDirCluster));
        stream.Write(BitConverter.GetBytes(superblockData.BackupBlock1));
        stream.Write(BitConverter.GetBytes(superblockData.BackupBlock2));

        stream.WriteNullBytes(8);

        for (int i = 0; i < 32; i++)
        {
            if (i < superblockData.IndirectFATClusters.Count)
            {
                var ifc = BitConverter.GetBytes(superblockData.IndirectFATClusters[i]);
                stream.Write(ifc);
                continue;
            }

            stream.Write(BitConverter.GetBytes((uint)0));
        }

        for (int i = 0; i < 32; i++)
        {
            if (i < superblockData.BadBlockList.Count)
            {
                var bbl = BitConverter.GetBytes(superblockData.BadBlockList[i]);
                stream.Write(bbl);
                continue;
            }

            stream.Write(BitConverter.GetBytes((uint)255));
        }

        stream.WriteByte(superblockData.CardType);
        stream.WriteByte((byte)superblockData.CardFlags);
    }

    private static string ReadMagicString(Stream stream)
    {
        Span<byte> buffer = new byte[28];
        stream.ReadExactly(buffer);

        var magicString = Encoding.ASCII.GetString(buffer);
        if (magicString != "Sony PS2 Memory Card Format ")
        {
            throw new InvalidDataException("Sony Memory Card Not Formatted");
        }

        return magicString;
    }

    private static string ReadVersion(Stream stream)
    {
        Span<byte> buffer = new byte[12];
        stream.ReadExactly(buffer);
        return Encoding.ASCII.GetString(buffer);
    }

    private static ushort ReadPageLength(Stream stream)
    {
        var buffer = stream.ReadHalf();
        return BitConverter.ToUInt16(buffer);
    }

    private static ushort ReadPagesPerCluster(Stream stream)
    {
        var buffer = stream.ReadHalf();
        return BitConverter.ToUInt16(buffer);
    }

    private static ushort ReadPagesPerBlock(Stream stream)
    {
        var buffer = stream.ReadHalf();
        return BitConverter.ToUInt16(buffer);
    }

    private static uint ReadClustersPerCard(Stream stream)
    {
        var buffer = stream.ReadWord();
        return BitConverter.ToUInt32(buffer);
    }

    private static uint ReadAllocOffset(Stream stream)
    {
        var buffer = stream.ReadWord();
        return BitConverter.ToUInt32(buffer);
    }

    private static uint ReadAllocEnd(Stream stream)
    {
        var buffer = stream.ReadWord();
        return BitConverter.ToUInt32(buffer);
    }

    private static uint ReadRootDirCluster(Stream stream)
    {
        var buffer = stream.ReadWord();
        return BitConverter.ToUInt32(buffer);
    }

    private static uint ReadBackupBlock1(Stream stream)
    {
        var buffer = stream.ReadWord();
        return BitConverter.ToUInt32(buffer);
    }

    private static uint ReadBackupBlock2(Stream stream)
    {
        var buffer = stream.ReadWord();
        return BitConverter.ToUInt32(buffer);
    }

    private static IEnumerable<uint> ReadIfcList(Stream stream)
    {
        return Enumerable.Range(0, 32)
            .Select(_ => BitConverter.ToUInt32(stream.ReadWord()))
            .TakeWhile(ifc => ifc > 0);
    }

    private static IEnumerable<uint> ReadBadBlockList(Stream stream)
    {
        return Enumerable.Range(0, 32)
            .Select(_ => BitConverter.ToUInt32(stream.ReadWord()))
            .TakeWhile(bb => bb < 255);
    }
}
