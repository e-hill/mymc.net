namespace MyMc.Models;

public sealed class MemoryCardSaveIcon
{
    public MemoryCardSaveIcon()
    {
    }

    internal MemoryCardSaveIcon(IconFile iconFile, IconSys iconSys)
    {
        Name = iconSys.IconFileNormal;
        VertexCount = iconFile.VertexCount;
        AnimationShapes = iconFile.AnimationShapes;
        Positions = Array.AsReadOnly(iconFile.Positions
            .Select(frame => new ReadOnlyMemory<double>([.. frame]))
            .ToArray());
        Normals = new ReadOnlyMemory<double>([.. iconFile.Normals]);
        Uvs = new ReadOnlyMemory<double>([.. iconFile.Uvs]);
        VertexColors = new ReadOnlyMemory<byte>([.. iconFile.VertexColors]);
        Texture = iconFile.Texture == null
            ? null
            : new ReadOnlyMemory<byte>([.. iconFile.Texture]);
        FrameLength = iconFile.FrameLength;
        AnimationSpeed = iconFile.AnimationSpeed;
        PlayOffset = iconFile.PlayOffset;
        FrameCount = iconFile.FrameCount;
        BackgroundColor = new MemoryCardIconBackgroundColor(
            (byte)iconSys.BackgroundColors[0],
            (byte)iconSys.BackgroundColors[1],
            (byte)iconSys.BackgroundColors[2],
            byte.MaxValue);
        Lighting = new MemoryCardIconLighting(
            ToCoords(iconSys.AmbientLightColor),
            ToCoords(iconSys.LightDirection1),
            ToCoords(iconSys.LightColor1),
            ToCoords(iconSys.LightDirection2),
            ToCoords(iconSys.LightColor2),
            ToCoords(iconSys.LightDirection3),
            ToCoords(iconSys.LightColor3));
    }

    public string Name { get; set; } = "";
    public uint VertexCount { get; set; }
    public uint AnimationShapes { get; set; }
    public IReadOnlyList<ReadOnlyMemory<double>> Positions { get; set; } = [];
    public ReadOnlyMemory<double> Normals { get; set; }
    public ReadOnlyMemory<double> Uvs { get; set; }
    public ReadOnlyMemory<byte> VertexColors { get; set; }
    public ReadOnlyMemory<byte>? Texture { get; set; }
    public uint FrameLength { get; set; }
    public float AnimationSpeed { get; set; }
    public uint PlayOffset { get; set; }
    public uint FrameCount { get; set; }
    public MemoryCardIconBackgroundColor BackgroundColor { get; set; }
    public MemoryCardIconLighting Lighting { get; set; }

    private static Coords ToCoords(double[] value) =>
        new((float)value[0], (float)value[1], (float)value[2]);
}

public readonly record struct MemoryCardIconBackgroundColor(byte R, byte G, byte B, byte A);

public readonly record struct MemoryCardIconLighting(
    Coords Ambient,
    Coords LightDirection1,
    Coords LightColor1,
    Coords LightDirection2,
    Coords LightColor2,
    Coords LightDirection3,
    Coords LightColor3);

public readonly record struct Coords(float X, float Y, float Z);
