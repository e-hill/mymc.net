using System.Text;

namespace MyMc.Models;

public class AllocatableClustersData
{
    public List<DirectoryEntry> Directories { get; set; } = [];

    public override string ToString()
    {
        StringBuilder sb = new();

        foreach (var entry in Directories)
        {
            if (entry.Name == "." || entry.Name == "..") continue;

            sb.AppendLine();
            sb.AppendLine(entry.Name);
            foreach (var file in entry.Files)
            {
                sb.AppendLine($"  - {file.Name}");
            }
        }

        return sb.ToString();
    }
}
