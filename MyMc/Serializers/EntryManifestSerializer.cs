using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using MyMc.Models;

namespace MyMc.Serializers;

internal static class EntryManifestSerializer
{
    private const string DirectoryPrefix = "m1d.";
    private const string FilePrefix = "m1f.";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        // The JSON payload is Base64Url-encoded before it is exposed to consumers.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string SerializeDirectory(DirectoryEntry directory) =>
        Serialize(directory, DirectoryPrefix);

    public static string SerializeFile(FileEntry file) =>
        Serialize(file, FilePrefix);

    private static string Serialize(Entry entry, string prefix)
    {
        var metadata = new EntryManifestV1(
            entry.Name,
            entry.Length,
            entry.CreationTime,
            entry.Cluster,
            entry.DirEntry,
            entry.ModifiedTime,
            entry.Attribute);

        var utf8Json = JsonSerializer.SerializeToUtf8Bytes(metadata, SerializerOptions);
        var base64Url = Convert.ToBase64String(utf8Json)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        return prefix + base64Url;
    }

    private sealed record EntryManifestV1(
        [property: JsonPropertyName("n")] string Name,
        [property: JsonPropertyName("l")] uint Length,
        [property: JsonPropertyName("ct")] DateTimeOffset CreationTime,
        [property: JsonPropertyName("c")] uint Cluster,
        [property: JsonPropertyName("de")] uint DirEntry,
        [property: JsonPropertyName("mt")] DateTimeOffset ModifiedTime,
        [property: JsonPropertyName("a")] uint Attribute);
}
