namespace MyMc.Models;

public sealed class MemoryCardSaveIcon
{
    public MemoryCardSaveIcon()
    {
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
    public uint BackgroundTransparency { get; set; }
    public MemoryCardIconBackground Background { get; set; }
    public MemoryCardIconLighting Lighting { get; set; }
}

public readonly record struct MemoryCardIconBackground(
    MemoryCardIconBackgroundColor TopLeft,
    MemoryCardIconBackgroundColor TopRight,
    MemoryCardIconBackgroundColor BottomLeft,
    MemoryCardIconBackgroundColor BottomRight);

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
