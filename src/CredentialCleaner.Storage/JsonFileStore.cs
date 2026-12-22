using System.Text.Json;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Storage;

/// <summary>Einzige Stelle, die die Datendateien liest und schreibt.</summary>
internal sealed class JsonFileStore<T>(string path)
    where T : class
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public bool Exists => File.Exists(path);

    public Result<T> Read() =>
        FileGuard.Run(() =>
        {
            using var stream = File.OpenRead(path);
            return JsonSerializer.Deserialize<T>(stream, Options) ?? throw new JsonException();
        });

    /// <summary>Eine fehlende Datei ist kein Fehler. Eine beschädigte wird nicht überschrieben.</summary>
    public Result<T> ReadOr(T fallback) => Exists ? Read() : Result.Success(fallback);

    /// <summary>Erst vollständig daneben schreiben, dann ersetzen. So bleibt nie eine halbe Datei zurück.</summary>
    public Result<T> Write(T value) =>
        FileGuard.Run(() =>
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var temporary = path + StorageFileNames.TemporaryExtension;
            using (var stream = File.Create(temporary))
            {
                JsonSerializer.Serialize(stream, value, Options);
                stream.Flush(flushToDisk: true);
            }

            File.Move(temporary, path, overwrite: true);
            return value;
        });
}
