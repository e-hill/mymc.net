using System.Buffers.Binary;
using System.Text;
using MyMc.Models;
using MyMc.Utilities;

namespace MyMc.SubProcessors;

public class EntrySubProcessor()
{
    public static DirectoryEntry ReadDirectory(Span<byte> buffer)
    {
        var entry = new DirectoryEntry();
        return ReadData(buffer, entry);
    }

    public static FileEntry ReadFile(Span<byte> buffer)
    {
        var entry = new FileEntry();
        return ReadData(buffer, entry);
    }

    private static T ReadData<T>(Span<byte> buffer, T entry) where T : Entry
    {
        entry.Length = BinaryPrimitives.ReadUInt32LittleEndian(buffer[..4]);
        entry.CreationTime = ReadDateTime(buffer[4..12]).ToUniversalTime();
        entry.Cluster = BinaryPrimitives.ReadUInt32LittleEndian(buffer[12..16]);
        entry.DirEntry = BinaryPrimitives.ReadUInt32LittleEndian(buffer[16..20]);
        entry.ModifiedTime = ReadDateTime(buffer[20..28]).ToUniversalTime();
        entry.Attribute = BinaryPrimitives.ReadUInt32LittleEndian(buffer[28..32]);
        entry.Name = Encoding.ASCII.GetString(ByteUtilities.ZeroTerminate(buffer[60..92]));

        return entry;
    }

    private static DateTimeOffset ReadDateTime(Span<byte> buffer)
    {
        return new DateTimeOffset(
            BinaryPrimitives.ReadUInt16LittleEndian(buffer[6..8]), // year
            buffer[5], // month
            buffer[4], // day
            buffer[3], // hour
            buffer[2], // minute
            buffer[1], TimeSpan.FromHours(9)); // second
    }
}
