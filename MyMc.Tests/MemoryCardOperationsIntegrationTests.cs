using Microsoft.Extensions.DependencyInjection;
using MyMc.Models;
using Xunit;

namespace MyMc.Tests;

public sealed class MemoryCardOperationsIntegrationTests
{
    private readonly IMemoryCardOperations _memoryCardOperations;

    public MemoryCardOperationsIntegrationTests()
    {
        var options = new MyMcRegistrationOptions(EnableEccChecks: true);
        using var serviceProvider = new ServiceCollection()
            .AddMyMc(options)
            .BuildServiceProvider();

        _memoryCardOperations = serviceProvider.GetRequiredService<IMemoryCardOperations>();
    }

    [Fact]
    public void AddMyMcRegistersConfiguredOptionsAndOperations()
    {
        var options = new MyMcRegistrationOptions(EnableEccChecks: true);
        using var serviceProvider = new ServiceCollection()
            .AddMyMc(options)
            .BuildServiceProvider();

        Assert.Equal(options, serviceProvider.GetRequiredService<MyMcRegistrationOptions>());

        var operations = serviceProvider.GetRequiredService<IMemoryCardOperations>();
        var memoryCard = operations.Read(Path.Combine("data", "memory-card.ps2"));

        Assert.NotEmpty(memoryCard.Saves);

        var secondMemoryCard = operations.Read(Path.Combine("data", "memory-card.ps2"));

        Assert.Equal(
            memoryCard.Saves.Select(save => save.DirectoryName),
            secondMemoryCard.Saves.Select(save => save.DirectoryName));
    }

    [Fact(Skip = "Waiting to finish data writing operations.")]
    public void WriteThenRead_PreservesInitialCardAndOrderedMutations()
    {
        var card = CreateInitialCard();
        var testDirectory = Path.Combine(Path.GetTempPath(), $"MyMc.Tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(testDirectory);
        var inCardPath = Path.Combine(testDirectory, "memory-card.ps2");
        var outCardPath = Path.Combine(testDirectory, "round-trip.ps2");

        File.Copy(Path.Combine("data", "memory-card.ps2"), inCardPath);

        try
        {
            WriteAndAssertRoundTrip(card, inCardPath, outCardPath);

            var firstSave = card.Saves.Single(save => save.DirectoryName == "SAVE_A");
            firstSave.Title = "Updated title";
            firstSave.ModifiedTime = new DateTimeOffset(2024, 2, 3, 4, 5, 6, TimeSpan.Zero);
            firstSave.Files.Single(file => file.Name == "DATA.BIN").Data = new byte[] { 9, 8, 7, 6 };
            firstSave.Files.Single(file => file.Name == "DATA.BIN").Length = 4;
            firstSave.Icon!.Texture = new byte[] { 0x11, 0x22, 0x33 };
            firstSave.Icon.Background = new MemoryCardIconBackground(
                new MemoryCardIconBackgroundColor(8, 16, 24, 255),
                new MemoryCardIconBackgroundColor(8, 16, 24, 255),
                new MemoryCardIconBackgroundColor(8, 16, 24, 255),
                new MemoryCardIconBackgroundColor(8, 16, 24, 255));
            WriteAndAssertRoundTrip(card, inCardPath, outCardPath);

            firstSave.Files.Add(CreateFile(
                "NEW.DAT",
                "SAVE_A/NESTED/NEW.DAT",
                [0, 1, 0, 255],
                new DateTimeOffset(2022, 3, 4, 5, 6, 8, TimeSpan.Zero)));
            WriteAndAssertRoundTrip(card, inCardPath, outCardPath);

            firstSave.Files.RemoveAll(file => file.Name == "EMPTY.DAT");
            card.Saves.Add(CreateSave(
                "SAVE_C",
                "Third save",
                new DateTimeOffset(2021, 7, 8, 9, 10, 12, TimeSpan.Zero),
                [CreateFile(
                    "CONFIG.SYS",
                    "SAVE_C/CONFIG.SYS",
                    [0x10, 0x20, 0x30],
                    new DateTimeOffset(2021, 7, 8, 9, 10, 12, TimeSpan.Zero))]));
            WriteAndAssertRoundTrip(card, inCardPath, outCardPath);

            card.Saves.RemoveAll(save => save.DirectoryName == "SAVE_B");
            WriteAndAssertRoundTrip(card, inCardPath, outCardPath);
        }
        finally
        {
            if (File.Exists(inCardPath))
                File.Delete(inCardPath);
            if (File.Exists(outCardPath))
                File.Delete(outCardPath);
            Directory.Delete(testDirectory);
        }
    }

    private void WriteAndAssertRoundTrip(MemoryCard expected, string inCardPath, string outCardPath)
    {
        using (var input = File.OpenRead(inCardPath))
        using (var output = new FileStream(outCardPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
            _memoryCardOperations.Write(input, output);

        var actual = _memoryCardOperations.Read(outCardPath);
        AssertCardsEqual(expected, actual);
    }

    private static void AssertCardsEqual(MemoryCard expected, MemoryCard actual)
    {
        var expectedSaves = expected.Saves.OrderBy(save => save.DirectoryName, StringComparer.Ordinal).ToArray();
        var actualSaves = actual.Saves.OrderBy(save => save.DirectoryName, StringComparer.Ordinal).ToArray();
        Assert.Equal(expectedSaves.Length, actualSaves.Length);

        for (var saveIndex = 0; saveIndex < expectedSaves.Length; saveIndex++)
        {
            var expectedSave = expectedSaves[saveIndex];
            var actualSave = actualSaves[saveIndex];
            Assert.Equal(expectedSave.DirectoryName, actualSave.DirectoryName);
            Assert.Equal(expectedSave.Title, actualSave.Title);
            Assert.Equal(expectedSave.CreationTime, actualSave.CreationTime);
            Assert.Equal(expectedSave.ModifiedTime, actualSave.ModifiedTime);
            AssertIconsEqual(expectedSave.Icon, actualSave.Icon);

            var expectedFiles = expectedSave.Files.OrderBy(file => file.RelativePath, StringComparer.Ordinal).ToArray();
            var actualFiles = actualSave.Files.OrderBy(file => file.RelativePath, StringComparer.Ordinal).ToArray();
            Assert.Equal(expectedFiles.Length, actualFiles.Length);

            for (var fileIndex = 0; fileIndex < expectedFiles.Length; fileIndex++)
            {
                var expectedFile = expectedFiles[fileIndex];
                var actualFile = actualFiles[fileIndex];
                Assert.Equal(expectedFile.Name, actualFile.Name);
                Assert.Equal(expectedFile.RelativePath, actualFile.RelativePath);
                Assert.Equal(expectedFile.Length, actualFile.Length);
                Assert.Equal(expectedFile.CreationTime, actualFile.CreationTime);
                Assert.Equal(expectedFile.ModifiedTime, actualFile.ModifiedTime);
                Assert.Equal(expectedFile.Data.ToArray(), actualFile.Data.ToArray());
            }
        }

        Assert.Equal(actual.Storage.TotalClusters, actual.Storage.UsedClusters + actual.Storage.FreeClusters);
        Assert.Equal(actual.Storage.TotalBytes, actual.Storage.UsedBytes + actual.Storage.FreeBytes);
    }

    private static void AssertIconsEqual(MemoryCardSaveIcon? expected, MemoryCardSaveIcon? actual)
    {
        Assert.Equal(expected is null, actual is null);
        if (expected is null || actual is null)
            return;

        Assert.Equal(expected.Name, actual.Name);
        Assert.Equal(expected.VertexCount, actual.VertexCount);
        Assert.Equal(expected.AnimationShapes, actual.AnimationShapes);
        Assert.Equal(expected.Positions.Count, actual.Positions.Count);
        for (var index = 0; index < expected.Positions.Count; index++)
            Assert.Equal(expected.Positions[index].ToArray(), actual.Positions[index].ToArray());
        Assert.Equal(expected.Normals.ToArray(), actual.Normals.ToArray());
        Assert.Equal(expected.Uvs.ToArray(), actual.Uvs.ToArray());
        Assert.Equal(expected.VertexColors.ToArray(), actual.VertexColors.ToArray());
        Assert.Equal(expected.Texture?.ToArray(), actual.Texture?.ToArray());
        Assert.Equal(expected.FrameLength, actual.FrameLength);
        Assert.Equal(expected.AnimationSpeed, actual.AnimationSpeed);
        Assert.Equal(expected.PlayOffset, actual.PlayOffset);
        Assert.Equal(expected.FrameCount, actual.FrameCount);
        Assert.Equal(expected.Background, actual.Background, MemoryCardIconBackgroundComparer.Instance);
        Assert.Equal(expected.Lighting, actual.Lighting);
    }

    private sealed class MemoryCardIconBackgroundComparer : IEqualityComparer<MemoryCardIconBackground>
    {
        public static MemoryCardIconBackgroundComparer Instance { get; } = new();

        public bool Equals(MemoryCardIconBackground x, MemoryCardIconBackground y) =>
            x.TopLeft == y.TopLeft
            && x.TopRight == y.TopRight
            && x.BottomLeft == y.BottomLeft
            && x.BottomRight == y.BottomRight;

        public int GetHashCode(MemoryCardIconBackground background) =>
            HashCode.Combine(background.TopLeft, background.TopRight, background.BottomLeft, background.BottomRight);
    }

    private static MemoryCard CreateInitialCard() =>
        new()
        {
            Saves =
            [
                CreateSave(
                    "SAVE_A",
                    "First save",
                    new DateTimeOffset(2020, 1, 2, 3, 4, 6, TimeSpan.Zero),
                    [
                        CreateFile(
                            "DATA.BIN",
                            "SAVE_A/DATA.BIN",
                            [0, 1, 2, 255],
                            new DateTimeOffset(2020, 1, 2, 3, 4, 6, TimeSpan.Zero)),
                        CreateFile(
                            "EMPTY.DAT",
                            "SAVE_A/EMPTY.DAT",
                            [],
                            new DateTimeOffset(2020, 1, 2, 3, 4, 8, TimeSpan.Zero))
                    ],
                    CreateIcon()),
                CreateSave(
                    "SAVE_B",
                    "第二のセーブ",
                    new DateTimeOffset(2021, 6, 7, 8, 9, 10, TimeSpan.Zero),
                    [
                        CreateFile(
                            "STATE.BIN",
                            "SAVE_B/SUBDIR/STATE.BIN",
                            [0xAA, 0x55, 0x00, 0xFF, 0x7F],
                            new DateTimeOffset(2021, 6, 7, 8, 9, 10, TimeSpan.Zero))
                    ])
            ]
        };

    private static MemoryCardSaveIcon CreateIcon() =>
        new()
        {
            Name = "icon.icn",
            VertexCount = 3,
            AnimationShapes = 1,
            Positions = [new ReadOnlyMemory<double>([0, 1, 2, 3, 4, 5, 6, 7, 8])],
            Normals = new double[] { 0, 0, 1, 0, 1, 0, 1, 0, 0 },
            Uvs = new double[] { 0, 0, 1, 0, 0, 1 },
            VertexColors = new byte[] { 255, 0, 0, 255, 0, 255, 0, 255, 0, 0, 255, 255 },
            Texture = new byte[] { 1, 2, 3, 4 },
            FrameLength = 2,
            AnimationSpeed = 1.5F,
            PlayOffset = 1,
            FrameCount = 2,
            Background = new MemoryCardIconBackground(
                new MemoryCardIconBackgroundColor(1, 2, 3, 255),
                new MemoryCardIconBackgroundColor(1, 2, 3, 255),
                new MemoryCardIconBackgroundColor(1, 2, 3, 255),
                new MemoryCardIconBackgroundColor(1, 2, 3, 255)),
            Lighting = new MemoryCardIconLighting(
                new Coords(0, 0, 1),
                new Coords(1, 0, 0),
                new Coords(1, 1, 1),
                new Coords(0, 1, 0),
                new Coords(1, 0, 1),
                new Coords(0, 0, 1),
                new Coords(0, 1, 1))
        };

    private static MemoryCardSave CreateSave(
        string directoryName,
        string title,
        DateTimeOffset timestamp,
        List<MemoryCardSaveFile> files,
        MemoryCardSaveIcon? icon = null) =>
        new()
        {
            DirectoryName = directoryName,
            Title = title,
            CreationTime = timestamp,
            ModifiedTime = timestamp,
            Icon = icon,
            Files = files
        };

    private static MemoryCardSaveFile CreateFile(
        string name,
        string relativePath,
        byte[] data,
        DateTimeOffset timestamp) =>
        new()
        {
            Name = name,
            RelativePath = relativePath,
            Length = (uint)data.Length,
            CreationTime = timestamp,
            ModifiedTime = timestamp,
            Data = data
        };
}
