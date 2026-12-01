using System.Numerics;

namespace MyMc.Models;

public sealed class MemoryCardIcon
{
    internal MemoryCardIcon(IconFile iconFile, IconSys iconSys)
    {
        VertexCount = iconFile.VertexCount;
        AnimationShapes = iconFile.AnimationShapes;
        Positions = Array.AsReadOnly(iconFile.Positions
            .Select(frame => new ReadOnlyMemory<double>(frame.ToArray()))
            .ToArray());
        Normals = new ReadOnlyMemory<double>(iconFile.Normals.ToArray());
        Uvs = new ReadOnlyMemory<double>(iconFile.Uvs.ToArray());
        VertexColors = new ReadOnlyMemory<byte>(iconFile.VertexColors.ToArray());
        Texture = iconFile.Texture == null
            ? null
            : new ReadOnlyMemory<byte>(iconFile.Texture.ToArray());
        FrameLength = iconFile.FrameLength;
        AnimationSpeed = iconFile.AnimationSpeed;
        PlayOffset = iconFile.PlayOffset;
        FrameCount = iconFile.FrameCount;

        var backgroundColors = iconSys.BackgroundColors;
        BackgroundColor = new MemoryCardIconBackgroundColor(
            (byte)iconSys.BackgroundColors[0],
            (byte)iconSys.BackgroundColors[1],
            (byte)iconSys.BackgroundColors[2],
            byte.MaxValue);
        Lighting = new MemoryCardIconLighting(
            ToVector3(iconSys.AmbientLightColor),
            ToVector3(iconSys.LightDirection1),
            ToVector3(iconSys.LightColor1),
            ToVector3(iconSys.LightDirection2),
            ToVector3(iconSys.LightColor2),
            ToVector3(iconSys.LightDirection3),
            ToVector3(iconSys.LightColor3));
    }

    public uint VertexCount { get; }
    public uint AnimationShapes { get; }
    public IReadOnlyList<ReadOnlyMemory<double>> Positions { get; }
    public ReadOnlyMemory<double> Normals { get; }
    public ReadOnlyMemory<double> Uvs { get; }
    public ReadOnlyMemory<byte> VertexColors { get; }
    public ReadOnlyMemory<byte>? Texture { get; }
    public uint FrameLength { get; }
    public float AnimationSpeed { get; }
    public uint PlayOffset { get; }
    public uint FrameCount { get; }
    public MemoryCardIconBackgroundColor BackgroundColor { get; }
    public MemoryCardIconLighting Lighting { get; }

    private static Vector3 ToVector3(double[] value) =>
        new((float)value[0], (float)value[1], (float)value[2]);
}

public readonly record struct MemoryCardIconBackgroundColor(byte R, byte G, byte B, byte A);

public readonly record struct MemoryCardIconLighting(
    Vector3 Ambient,
    Vector3 LightDirection1,
    Vector3 LightColor1,
    Vector3 LightDirection2,
    Vector3 LightColor2,
    Vector3 LightDirection3,
    Vector3 LightColor3);
