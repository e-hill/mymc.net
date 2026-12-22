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

    public static EntryManifestV1 DeserializeDirectory(string manifest) =>
        Deserialize(manifest, DirectoryPrefix);

    public static EntryManifestV1 DeserializeFile(string manifest) =>
        Deserialize(manifest, FilePrefix);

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

    private static EntryManifestV1 Deserialize(string manifest, string prefix)
    {
        if (string.IsNullOrEmpty(manifest))
            throw new ArgumentOutOfRangeException(nameof(manifest));

        if (!manifest.StartsWith(prefix, StringComparison.Ordinal))
            throw new FormatException($"The entry manifest must start with '{prefix}'.");

        var base64Url = manifest[prefix.Length..]
            .Replace('-', '+')
            .Replace('_', '/');
        base64Url = base64Url.PadRight(base64Url.Length + (4 - base64Url.Length % 4) % 4, '=');

        var json = Convert.FromBase64String(base64Url);
        return JsonSerializer.Deserialize<EntryManifestV1>(json)
            ?? throw new FormatException("The entry manifest does not contain metadata.");
    }

    internal sealed record EntryManifestV1(
        [property: JsonPropertyName("n")] string Name,
        [property: JsonPropertyName("l")] uint Length,
        [property: JsonPropertyName("ct")] DateTimeOffset CreationTime,
        [property: JsonPropertyName("c")] uint Cluster,
        [property: JsonPropertyName("de")] uint DirEntry,
        [property: JsonPropertyName("mt")] DateTimeOffset ModifiedTime,
        [property: JsonPropertyName("a")] uint Attribute);
}
