using System.Diagnostics;
using MyMc;
using MyMcConsoleApp.Icon;
using Microsoft.Extensions.DependencyInjection;

if (args.Length == 0)
{
    Console.WriteLine("Please provide a file path as an argument.");
    return;
}

var services = new ServiceCollection()
    .AddMyMc(new MyMcRegistrationOptions(EnableEccChecks: false));

using var serviceProvider = services.BuildServiceProvider();
var memoryCardOperations = serviceProvider.GetRequiredService<IMemoryCardOperations>();

var watch = new Stopwatch();
watch.Start();

using FileStream fileStream = new(args[0], FileMode.Open);
var memoryCard = memoryCardOperations.Read(fileStream);

watch.Stop();

Console.WriteLine(memoryCard);
Console.WriteLine("Execution time: " + watch.ElapsedMilliseconds);
Console.WriteLine("Press any button to continue...");
Console.Read();

foreach (var save in memoryCard.Saves)
{
    if (save.Icon == null) continue;
    DisplayIcon.Render(save.Icon, save.DirectoryName, save.Title);
}
