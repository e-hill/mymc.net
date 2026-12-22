using System.Diagnostics;
using MyMc;
using MyMcConsoleApp.Icon;
using Microsoft.Extensions.DependencyInjection;
using MyMc.Models;

if (args.Length == 0)
{
    Console.WriteLine("Please provide a file path as an argument.");
    return;
}

if (!Path.Exists(args[0]))
{
    Console.WriteLine("Path argument must point to an actual file or directory.");
    return;
}

var services = new ServiceCollection()
    .AddMyMc(new MyMcRegistrationOptions(EnableEccChecks: false));

using var serviceProvider = services.BuildServiceProvider();
var memoryCardOperations = serviceProvider.GetRequiredService<IMemoryCardOperations>();

var saves = new List<MemoryCardSave>();

var watch = new Stopwatch();
watch.Start();

if (File.Exists(args[0]))
{
    var memoryCard = memoryCardOperations.Read(args[0]);
    Console.WriteLine(memoryCard);
    saves.AddRange(memoryCard.Saves);
}
else if (Directory.Exists(args[0]))
{
    var save = memoryCardOperations.ReadDirectory(args[0]);
    saves.Add(save);
}

watch.Stop();

Console.WriteLine("Execution time: " + watch.ElapsedMilliseconds);
Console.WriteLine("Press any button to continue...");
Console.Read();

foreach (var save in saves)
{
    if (save.Icon == null) continue;
    DisplayIcon.Render(save.Icon, save.DirectoryName, save.Title);
}
