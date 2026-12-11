using Mapster;
using MyMc.Models;

namespace MyMc.Mappers;

internal static class MemoryCardSaveIconMapper
{
    private static readonly TypeAdapterConfig Configuration = new();

    static MemoryCardSaveIconMapper()
    {
        Configuration.NewConfig<MemoryCardSaveIconSource, MemoryCardSaveIcon>()
            .Map(memoryCardSaveIcon => memoryCardSaveIcon.Name, source => source.IconSys.IconFileNormal)
            .Map(memoryCardSaveIcon => memoryCardSaveIcon.VertexCount, source => source.IconFile.VertexCount)
            .Map(memoryCardSaveIcon => memoryCardSaveIcon.AnimationShapes, source => source.IconFile.AnimationShapes)
            .Map(
                memoryCardSaveIcon => memoryCardSaveIcon.Positions,
                source => Array.AsReadOnly(source.IconFile.Positions
                    .Select(frame => new ReadOnlyMemory<double>(frame.ToArray()))
                    .ToArray()))
            .Map(
                memoryCardSaveIcon => memoryCardSaveIcon.Normals,
                source => new ReadOnlyMemory<double>(source.IconFile.Normals.ToArray()))
            .Map(
                memoryCardSaveIcon => memoryCardSaveIcon.Uvs,
                source => new ReadOnlyMemory<double>(source.IconFile.Uvs.ToArray()))
            .Map(
                memoryCardSaveIcon => memoryCardSaveIcon.VertexColors,
                source => new ReadOnlyMemory<byte>(source.IconFile.VertexColors.ToArray()))
            .Map(
                memoryCardSaveIcon => memoryCardSaveIcon.Texture,
                source => source.IconFile.Texture == null
                    ? null
                    : new ReadOnlyMemory<byte>(source.IconFile.Texture.ToArray()))
            .Map(memoryCardSaveIcon => memoryCardSaveIcon.FrameLength, source => source.IconFile.FrameLength)
            .Map(memoryCardSaveIcon => memoryCardSaveIcon.AnimationSpeed, source => source.IconFile.AnimationSpeed)
            .Map(memoryCardSaveIcon => memoryCardSaveIcon.PlayOffset, source => source.IconFile.PlayOffset)
            .Map(memoryCardSaveIcon => memoryCardSaveIcon.FrameCount, source => source.IconFile.FrameCount)
            .Map(memoryCardSaveIcon => memoryCardSaveIcon.BackgroundTransparency, source => source.IconSys.BackgroundTransparency)
            .Map(
                memoryCardSaveIcon => memoryCardSaveIcon.Background,
                source => new MemoryCardIconBackground(
                    TopLeft: new MemoryCardIconBackgroundColor(
                        (byte)source.IconSys.BackgroundColors[0],
                        (byte)source.IconSys.BackgroundColors[1],
                        (byte)source.IconSys.BackgroundColors[2],
                        (byte)source.IconSys.BackgroundColors[3]),
                    TopRight: new MemoryCardIconBackgroundColor(
                        (byte)source.IconSys.BackgroundColors[4],
                        (byte)source.IconSys.BackgroundColors[5],
                        (byte)source.IconSys.BackgroundColors[6],
                        (byte)source.IconSys.BackgroundColors[7]),
                    BottomLeft: new MemoryCardIconBackgroundColor(
                        (byte)source.IconSys.BackgroundColors[8],
                        (byte)source.IconSys.BackgroundColors[9],
                        (byte)source.IconSys.BackgroundColors[10],
                        (byte)source.IconSys.BackgroundColors[11]),
                    BottomRight: new MemoryCardIconBackgroundColor(
                        (byte)source.IconSys.BackgroundColors[12],
                        (byte)source.IconSys.BackgroundColors[13],
                        (byte)source.IconSys.BackgroundColors[14],
                        (byte)source.IconSys.BackgroundColors[15])))
            .Map(
                memoryCardSaveIcon => memoryCardSaveIcon.Lighting,
                source => new MemoryCardIconLighting(
                    ToCoords(source.IconSys.AmbientLightColor),
                    ToCoords(source.IconSys.LightDirection1),
                    ToCoords(source.IconSys.LightColor1),
                    ToCoords(source.IconSys.LightDirection2),
                    ToCoords(source.IconSys.LightColor2),
                    ToCoords(source.IconSys.LightDirection3),
                    ToCoords(source.IconSys.LightColor3)));
    }

    public static MemoryCardSaveIcon Map(IconFile iconFile, IconSys iconSys) =>
        new MemoryCardSaveIconSource(iconFile, iconSys).Adapt<MemoryCardSaveIcon>(Configuration);

    private static Coords ToCoords(double[] value) =>
        new((float)value[0], (float)value[1], (float)value[2]);

    private sealed record MemoryCardSaveIconSource(IconFile IconFile, IconSys IconSys);
}
