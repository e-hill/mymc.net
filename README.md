# MyMc.Net

Read PlayStation 2 memory-card images and access their saves, files, icons, and
logical storage statistics:

```csharp
using MyMc;

using var stream = File.OpenRead("memory-card.ps2");
var memoryCard = MemoryCardOperations.Read(stream);

foreach (var file in memoryCard.Files)
{
    Console.WriteLine($"{file.RelativePath}: {file.Length} bytes");
}

foreach (var save in memoryCard.Saves)
{
    Console.WriteLine($"{save.DirectoryName}: {save.Title}");
    if (save.Icon is { } icon)
    {
        Console.WriteLine($"Icon vertices: {icon.VertexCount}");
    }
}

Console.WriteLine($"Free logical space: {memoryCard.Storage.FreeBytes} bytes");
```

For dependency injection, register the library and resolve
`IMemoryCardOperations`. Pass registration options when adding MyMc to configure
behavior for the application:

```csharp
using Microsoft.Extensions.DependencyInjection;
using MyMc;

var services = new ServiceCollection()
    .AddMyMc(new MyMcRegistration.MyMcRegistrationOptions(EnableEccChecks: true));
using var serviceProvider = services.BuildServiceProvider();

var operations = serviceProvider.GetRequiredService<IMemoryCardOperations>();
using var stream = File.OpenRead("memory-card.ps2");
var memoryCard = operations.Read(stream);
```

`MemoryCard.Files` is a flat, read-only collection with slash-separated paths
relative to the card root. File contents are exposed as `ReadOnlyMemory<byte>`.
`MemoryCard.Saves` exposes each root save directory and its title and optional
normal icon. The icon includes read-only mesh animation data and decoded RGB
texture data. Storage byte counts describe logical user-data capacity and
exclude page spare bytes.