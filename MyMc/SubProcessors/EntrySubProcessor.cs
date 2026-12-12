using System.Text;
using MyMc.Extensions;
using MyMc.Models;
using MyMc.Utilities;

namespace MyMc.SubProcessors;

public class EntrySubProcessor()
{
    public static DirectoryEntry ReadDirectory(Stream stream)
    {
        var entry = new DirectoryEntry();
        return ReadData(stream, entry);
    }

    public static FileEntry ReadFile(Stream stream)
    {
        var entry = new FileEntry();
        return ReadData(stream, entry);
    }

    private static T ReadData<T>(Stream stream, T entry) where T : Entry
    {
        var buffer = stream.ReadWord();
        entry.Length = BitConverter.ToUInt32(buffer);

        buffer = new byte[8];
        stream.ReadExactly(buffer);

        var creationTime = new DateTimeOffset(
            BitConverter.ToUInt16([buffer[6], buffer[7]]), // year
            buffer[5], // month
            buffer[4], // day
            buffer[3], // hour
            buffer[2], // minute
            buffer[1], TimeSpan.FromHours(9)); // second

        entry.CreationTime = creationTime.ToUniversalTime();

        buffer = stream.ReadWord();
        entry.Cluster = BitConverter.ToUInt32(buffer);

        buffer = stream.ReadWord();
        entry.DirEntry = BitConverter.ToUInt32(buffer);

        buffer = new byte[8];
        stream.ReadExactly(buffer);

        var modifiedTime = new DateTimeOffset(
            BitConverter.ToUInt16([buffer[6], buffer[7]]), // year
            buffer[5], // month
            buffer[4], // day
            buffer[3], // hour
            buffer[2], // minute
            buffer[1], TimeSpan.FromHours(9)); // second

        entry.ModifiedTime = modifiedTime.ToUniversalTime();

        buffer = stream.ReadWord();
        entry.Attribute = BitConverter.ToUInt32(buffer);

        stream.Seek(28, SeekOrigin.Current);

        buffer = new byte[32];
        stream.ReadExactly(buffer);
        entry.Name = Encoding.ASCII.GetString(ByteUtilities.ZeroTerminate(buffer));

        return entry;
    }
}
