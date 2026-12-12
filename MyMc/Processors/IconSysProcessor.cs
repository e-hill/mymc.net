using System.Buffers.Binary;
using System.Text;
using MyMc.Models;
using MyMc.Utilities;

namespace MyMc.Processors;

public class IconSysProcessor
{
    private static readonly Encoding _shiftJis = Encoding.GetEncoding("shift-jis");

    public static IconSys ReadData(Span<byte> bytes)
    {
        var magic = Encoding.ASCII.GetString(bytes[0..4]);
        if (magic != "PS2D")
        {
            throw new Exception("Sony icon.sys File Not Formatted");
        }

        var fullTitle = ByteUtilities.ZeroTerminate(bytes[192..260]);
        var titleOffset = BinaryPrimitives.ReadUInt16LittleEndian(bytes[6..8]);
        var splitAt = titleOffset < fullTitle.Length ? titleOffset : fullTitle.Length;

        var shiftJisTitle1 = _shiftJis.GetString(fullTitle[..splitAt]);
        var shiftJisTitle2 = splitAt < fullTitle.Length ? _shiftJis.GetString(fullTitle[splitAt..]) : "";

        var normalizedTitle1 = ShiftJisUtilities.NormalizeText(shiftJisTitle1);
        var normalizedTitle2 = ShiftJisUtilities.NormalizeText(shiftJisTitle2);

        var iconSys = new IconSys
        {
            Magic = magic,
            Title = (normalizedTitle1 ?? shiftJisTitle1, normalizedTitle2 ?? shiftJisTitle2),
            TitleInJis = (shiftJisTitle1, shiftJisTitle2),
            BackgroundTransparency = BinaryPrimitives.ReadUInt32LittleEndian(bytes[12..16]),
            BackgroundColors = ReadUInt32Sets(bytes[16..80]),
            LightDirection1 = ReadDoubleSets(bytes[80..96]),
            LightDirection2 = ReadDoubleSets(bytes[96..112]),
            LightDirection3 = ReadDoubleSets(bytes[112..128]),
            LightColor1 = ReadDoubleSets(bytes[128..144]),
            LightColor2 = ReadDoubleSets(bytes[144..160]),
            LightColor3 = ReadDoubleSets(bytes[160..176]),
            AmbientLightColor = ReadDoubleSets(bytes[176..192]),
            IconFileNormal = Encoding.ASCII.GetString(ByteUtilities.ZeroTerminate(bytes[260..324])),
            IconFileCopy = Encoding.ASCII.GetString(ByteUtilities.ZeroTerminate(bytes[324..388])),
            IconFileDelete = Encoding.ASCII.GetString(ByteUtilities.ZeroTerminate(bytes[388..452])),
        };

        return iconSys;
    }

    private static uint[] ReadUInt32Sets(Span<byte> bytes)
    {
        var values = new uint[bytes.Length / 4];
        var i = 0;

        while (!bytes.IsEmpty)
        {
            values[i] = BinaryPrimitives.ReadUInt32LittleEndian(bytes[..4]);
            i++;
            bytes = bytes[4..];
        }

        return values;
    }

    private static double[] ReadDoubleSets(Span<byte> bytes)
    {
        var values = new double[bytes.Length / 4];
        var i = 0;

        while (!bytes.IsEmpty)
        {
            values[i] = BinaryPrimitives.ReadSingleLittleEndian(bytes[..4]);
            i++;
            bytes = bytes[4..];
        }

        return values;
    }
}
