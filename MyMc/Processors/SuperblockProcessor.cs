using System.Text;
using MyMc.Extensions;
using MyMc.Models;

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

        ReadMagicString(stream, superblockData);
        ReadVersion(stream, superblockData);
        ReadPageLength(stream, superblockData);
        ReadPagesPerCluster(stream, superblockData);
        ReadPagesPerBlock(stream, superblockData);

        // advance past unused bytes
        stream.Seek(ByteLengths.Half, SeekOrigin.Current);

        ReadClustersPerCard(stream, superblockData);
        ReadAllocOffset(stream, superblockData);
        ReadAllocEnd(stream, superblockData);
        ReadRootDirCluster(stream, superblockData);
        ReadBackupBlock1(stream, superblockData);
        ReadBackupBlock2(stream, superblockData);

        // advance past additional unused bytes
        stream.Seek(8, SeekOrigin.Current);

        ReadIfcList(stream, superblockData);
        ReadBadBlockList(stream, superblockData);
        ReadCardType(stream, superblockData);
        ReadCardFlags(stream, superblockData);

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

            stream.WriteNullBytes(4);
        }

        for (int i = 0; i < 32; i++)
        {
            if (i < superblockData.BadBlockList.Count)
            {
                var bbl = BitConverter.GetBytes(superblockData.BadBlockList[i]);
                stream.Write(bbl);
                continue;
            }

            stream.WriteMaxBytes(4);
        }

        stream.WriteByte(superblockData.CardType);
        stream.WriteByte(superblockData.CardFlags);
    }

    private static void ReadMagicString(Stream stream, SuperblockData superblockData)
    {
        Span<byte> buffer = new byte[28];
        stream.ReadExactly(buffer);

        var magicString = Encoding.ASCII.GetString(buffer);
        if (magicString != "Sony PS2 Memory Card Format ")
        {
            throw new Exception("Sony Memory Card Not Formatted");
        }

        superblockData.Magic = magicString;
    }

    private static void ReadVersion(Stream stream, SuperblockData superblockData)
    {
        Span<byte> buffer = new byte[12];
        stream.ReadExactly(buffer);

        var version = Encoding.ASCII.GetString(buffer);
        superblockData.Version = version;
    }

    private static void ReadPageLength(Stream stream, SuperblockData superblockData)
    {
        var buffer = stream.ReadHalf();
        superblockData.PageDataLengthInBytes = BitConverter.ToUInt16(buffer);
    }

    private static void ReadPagesPerCluster(Stream stream, SuperblockData superblockData)
    {
        var buffer = stream.ReadHalf();
        superblockData.PagesPerCluster = BitConverter.ToUInt16(buffer);
    }

    private static void ReadPagesPerBlock(Stream stream, SuperblockData superblockData)
    {
        var buffer = stream.ReadHalf();
        superblockData.PagesPerBlock = BitConverter.ToUInt16(buffer);
    }

    private static void ReadClustersPerCard(Stream stream, SuperblockData superblockData)
    {
        var buffer = stream.ReadWord();
        superblockData.TotalClusters = BitConverter.ToUInt32(buffer);
    }

    private static void ReadAllocOffset(Stream stream, SuperblockData superblockData)
    {
        var buffer = stream.ReadWord();
        superblockData.AllocOffset = BitConverter.ToUInt32(buffer);
    }

    private static void ReadAllocEnd(Stream stream, SuperblockData superblockData)
    {
        var buffer = stream.ReadWord();
        superblockData.AllocEnd = BitConverter.ToUInt32(buffer);
    }

    private static void ReadRootDirCluster(Stream stream, SuperblockData superblockData)
    {
        var buffer = stream.ReadWord();
        superblockData.RootDirCluster = BitConverter.ToUInt32(buffer);
    }

    private static void ReadBackupBlock1(Stream stream, SuperblockData superblockData)
    {
        var buffer = stream.ReadWord();
        superblockData.BackupBlock1 = BitConverter.ToUInt32(buffer);
    }

    private static void ReadBackupBlock2(Stream stream, SuperblockData superblockData)
    {
        var buffer = stream.ReadWord();
        superblockData.BackupBlock2 = BitConverter.ToUInt32(buffer);
    }

    private static void ReadIfcList(Stream stream, SuperblockData superblockData)
    {
        for (int i = 0; i < 32; i++)
        {
            var buffer = stream.ReadWord();
            var ifc = BitConverter.ToUInt32(buffer);

            if (ifc > 0)
                superblockData.IndirectFATClusters.Add(ifc);
        }
    }

    private static void ReadBadBlockList(Stream stream, SuperblockData superblockData)
    {
        for (int i = 0; i < 32; i++)
        {
            var buffer = stream.ReadWord();
            var badBlock = BitConverter.ToUInt32(buffer);

            if (badBlock < 255)
                superblockData.BadBlockList.Add(badBlock);
        }
    }

    private static void ReadCardType(Stream stream, SuperblockData superblockData)
    {
        Span<byte> buffer = new byte[1];
        stream.ReadExactly(buffer);
        superblockData.CardType = buffer[0];
    }

    private static void ReadCardFlags(Stream stream, SuperblockData superblockData)
    {
        Span<byte> buffer = new byte[1];
        stream.ReadExactly(buffer);
        superblockData.CardFlags = buffer[0];
    }
}
