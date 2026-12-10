using System.Buffers.Binary;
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
        Span<byte> superblockBuffer = stackalloc byte[340];
        stream.ReadExactly(superblockBuffer);

        return new SuperblockData
        {
            Magic = ReadMagicString(superblockBuffer[..28]),
            Version = Encoding.ASCII.GetString(superblockBuffer[28..40]),
            PageDataLengthInBytes = BinaryPrimitives.ReadUInt16LittleEndian(superblockBuffer[40..42]),
            PagesPerCluster = BinaryPrimitives.ReadUInt16LittleEndian(superblockBuffer[42..44]),
            PagesPerBlock = BinaryPrimitives.ReadUInt16LittleEndian(superblockBuffer[44..46]),
            TotalClusters = BinaryPrimitives.ReadUInt32LittleEndian(superblockBuffer[48..52]),
            AllocOffset = BinaryPrimitives.ReadUInt32LittleEndian(superblockBuffer[52..56]),
            AllocEnd = BinaryPrimitives.ReadUInt32LittleEndian(superblockBuffer[56..60]),
            RootDirCluster = BinaryPrimitives.ReadUInt32LittleEndian(superblockBuffer[60..64]),
            BackupBlock1 = BinaryPrimitives.ReadUInt32LittleEndian(superblockBuffer[64..68]),
            BackupBlock2 = BinaryPrimitives.ReadUInt32LittleEndian(superblockBuffer[68..72]),
            IndirectFATClusters = ReadUInt32List(superblockBuffer.Slice(80, 32 * 4)),
            BadBlockList = ReadUInt32List(superblockBuffer.Slice(208, 32 * 4)),
            CardType = superblockBuffer[336],
            CardFlags = (MemoryCardFlags)superblockBuffer[337]
        };
    }

    public void WriteData(Stream stream, SuperblockData superblockData)
    {
        Span<byte> superblockBuffer = stackalloc byte[340];
        superblockBuffer.Clear();

        Encoding.ASCII.GetBytes(superblockData.Magic, superblockBuffer[..28]);
        Encoding.ASCII.GetBytes(superblockData.Version, superblockBuffer[28..40]);

        BinaryPrimitives.WriteUInt16LittleEndian(superblockBuffer[40..42], superblockData.PageDataLengthInBytes);
        BinaryPrimitives.WriteUInt16LittleEndian(superblockBuffer[42..44], superblockData.PagesPerCluster);
        BinaryPrimitives.WriteUInt16LittleEndian(superblockBuffer[44..46], superblockData.PagesPerBlock);
        BinaryPrimitives.WriteUInt32LittleEndian(superblockBuffer[48..52], superblockData.TotalClusters);
        BinaryPrimitives.WriteUInt32LittleEndian(superblockBuffer[52..56], superblockData.AllocOffset);
        BinaryPrimitives.WriteUInt32LittleEndian(superblockBuffer[56..60], superblockData.AllocEnd);
        BinaryPrimitives.WriteUInt32LittleEndian(superblockBuffer[60..64], superblockData.RootDirCluster);
        BinaryPrimitives.WriteUInt32LittleEndian(superblockBuffer[64..68], superblockData.BackupBlock1);
        BinaryPrimitives.WriteUInt32LittleEndian(superblockBuffer[68..72], superblockData.BackupBlock2);

        WriteUInt32List(superblockBuffer.Slice(80, 128), superblockData.IndirectFATClusters);
        WriteUInt32List(superblockBuffer.Slice(208, 128), superblockData.BadBlockList);

        superblockBuffer[336] = superblockData.CardType;
        superblockBuffer[337] = (byte)superblockData.CardFlags;

        // unused bytes
        superblockBuffer[47] = 0xFF;

        stream.Write(superblockBuffer);
    }

    private static string ReadMagicString(Span<byte> buffer)
    {
        var magicString = Encoding.ASCII.GetString(buffer);
        if (magicString != "Sony PS2 Memory Card Format ")
        {
            throw new InvalidDataException("Sony Memory Card Not Formatted");
        }

        return magicString;
    }

    private static List<uint> ReadUInt32List(Span<byte> buffer)
    {
        List<uint> values = [];

        while (!buffer.IsEmpty)
        {
            var val = BinaryPrimitives.ReadUInt32LittleEndian(buffer[..4]);
            values.Add(val);
            buffer = buffer[4..];
        }

        return values;
    }

    private static void WriteUInt32List(Span<byte> buffer, List<uint> values)
    {
        for (var i = 0; i < values.Count; i++)
        {
            BinaryPrimitives.WriteUInt32LittleEndian(buffer.Slice(i * 4, 4), values[i]);
        }
    }
}
