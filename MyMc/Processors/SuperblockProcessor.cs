using System.Text;
using MyMc.Extensions;
using MyMc.Models;

namespace MyMc.Processors;

public class SuperblockProcessor(SuperblockData superblockData) : IProcessor
{
    private readonly SuperblockData _superblockData = superblockData;

    public void ReadData(Stream stream)
    {
        ReadMagicString(stream);
        ReadVersion(stream);
        ReadPageLength(stream);
        ReadPagesPerCluster(stream);
        ReadPagesPerBlock(stream);

        // advance past unused bytes
        stream.Seek(ByteLengths.Half, SeekOrigin.Current);

        ReadClustersPerCard(stream);
        ReadAllocOffset(stream);
        ReadAllocEnd(stream);
        ReadRootDirCluster(stream);
        ReadBackupBlock1(stream);
        ReadBackupBlock2(stream);

        // advance past additional unused bytes
        stream.Seek(8, SeekOrigin.Current);

        ReadIfcList(stream);
        ReadBadBlockList(stream);
        ReadCardType(stream);
        ReadCardFlags(stream);
    }

    public void WriteData(Stream stream)
    {
        stream.Write(Encoding.ASCII.GetBytes(_superblockData.Magic));
        stream.Write(Encoding.ASCII.GetBytes(_superblockData.Version));
        stream.Write(BitConverter.GetBytes(_superblockData.PageDataLengthInBytes));
        stream.Write(BitConverter.GetBytes(_superblockData.PagesPerCluster));
        stream.Write(BitConverter.GetBytes(_superblockData.PagesPerBlock));

        stream.WriteNullBytes(ByteLengths.Half);

        stream.Write(BitConverter.GetBytes(_superblockData.TotalClusters));
        stream.Write(BitConverter.GetBytes(_superblockData.AllocOffset));
        stream.Write(BitConverter.GetBytes(_superblockData.AllocEnd));
        stream.Write(BitConverter.GetBytes(_superblockData.RootDirCluster));
        stream.Write(BitConverter.GetBytes(_superblockData.BackupBlock1));
        stream.Write(BitConverter.GetBytes(_superblockData.BackupBlock2));

        stream.WriteNullBytes(8);

        for (int i = 0; i < 32; i++)
        {
            if (i < _superblockData.IndirectFATClusters.Count)
            {
                var ifc = BitConverter.GetBytes(_superblockData.IndirectFATClusters[i]);
                stream.Write(ifc);
                continue;
            }

            stream.WriteNullBytes(4);
        }

        for (int i = 0; i < 32; i++)
        {
            if (i < _superblockData.BadBlockList.Count)
            {
                var bbl = BitConverter.GetBytes(_superblockData.BadBlockList[i]);
                stream.Write(bbl);
                continue;
            }

            stream.WriteMaxBytes(4);
        }

        stream.WriteByte(_superblockData.CardType);
        stream.WriteByte(_superblockData.CardFlags);
    }

    private void ReadMagicString(Stream stream)
    {
        Span<byte> buffer = new byte[28];
        stream.ReadExactly(buffer);

        var magicString = Encoding.ASCII.GetString(buffer);
        if (magicString != "Sony PS2 Memory Card Format ")
        {
            throw new Exception("Sony Memory Card Not Formatted");
        }

        _superblockData.Magic = magicString;
    }

    private void ReadVersion(Stream stream)
    {
        Span<byte> buffer = new byte[12];
        stream.ReadExactly(buffer);

        var version = Encoding.ASCII.GetString(buffer);
        _superblockData.Version = version;
    }

    private void ReadPageLength(Stream stream)
    {
        var buffer = stream.ReadHalf();
        _superblockData.PageDataLengthInBytes = BitConverter.ToUInt16(buffer);
    }

    private void ReadPagesPerCluster(Stream stream)
    {
        var buffer = stream.ReadHalf();
        _superblockData.PagesPerCluster = BitConverter.ToUInt16(buffer);
    }

    private void ReadPagesPerBlock(Stream stream)
    {
        var buffer = stream.ReadHalf();
        _superblockData.PagesPerBlock = BitConverter.ToUInt16(buffer);
    }

    private void ReadClustersPerCard(Stream stream)
    {
        var buffer = stream.ReadWord();
        _superblockData.TotalClusters = BitConverter.ToUInt32(buffer);
    }

    private void ReadAllocOffset(Stream stream)
    {
        var buffer = stream.ReadWord();
        _superblockData.AllocOffset = BitConverter.ToUInt32(buffer);
    }

    private void ReadAllocEnd(Stream stream)
    {
        var buffer = stream.ReadWord();
        _superblockData.AllocEnd = BitConverter.ToUInt32(buffer);
    }

    private void ReadRootDirCluster(Stream stream)
    {
        var buffer = stream.ReadWord();
        _superblockData.RootDirCluster = BitConverter.ToUInt32(buffer);
    }

    private void ReadBackupBlock1(Stream stream)
    {
        var buffer = stream.ReadWord();
        _superblockData.BackupBlock1 = BitConverter.ToUInt32(buffer);
    }

    private void ReadBackupBlock2(Stream stream)
    {
        var buffer = stream.ReadWord();
        _superblockData.BackupBlock2 = BitConverter.ToUInt32(buffer);
    }

    private void ReadIfcList(Stream stream)
    {
        for (int i = 0; i < 32; i++)
        {
            var buffer = stream.ReadWord();
            var ifc = BitConverter.ToUInt32(buffer);

            if (ifc > 0)
                _superblockData.IndirectFATClusters.Add(ifc);
        }
    }

    private void ReadBadBlockList(Stream stream)
    {
        for (int i = 0; i < 32; i++)
        {
            var buffer = stream.ReadWord();
            var badBlock = BitConverter.ToUInt32(buffer);

            if (badBlock < 255)
                _superblockData.BadBlockList.Add(badBlock);
        }
    }

    private void ReadCardType(Stream stream)
    {
        Span<byte> buffer = new byte[1];
        stream.ReadExactly(buffer);
        _superblockData.CardType = buffer[0];
    }

    private void ReadCardFlags(Stream stream)
    {
        Span<byte> buffer = new byte[1];
        stream.ReadExactly(buffer);
        _superblockData.CardFlags = buffer[0];
    }
}
