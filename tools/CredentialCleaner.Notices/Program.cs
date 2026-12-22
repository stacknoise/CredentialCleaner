using System.Text.Json;

namespace CredentialCleaner.Notices;

/// <summary>Erzeugt den Verwendungsnachweis. Mit <c>--check</c> wird nur verglichen.</summary>
internal static class Program
{
    private const string CheckOption = "--check";
    private const string OutdatedMessage =
        "Der Verwendungsnachweis ist veraltet: dotnet run --project tools/CredentialCleaner.Notices";

    private static async Task<int> Main(string[] args)
    {
        var components = await ComponentCatalog.LoadAsync();
        var files = new Dictionary<string, string>
        {
            [RepositoryPaths.EmbeddedNotices] = JsonSerializer.Serialize(components, JsonFormat.Options),
            [RepositoryPaths.PublishedNotices] = MarkdownFormat.Render(components),
        };
        return args.Contains(CheckOption) ? Check(files) : Write(files);
    }

    private static int Write(Dictionary<string, string> files)
    {
        foreach (var (path, content) in files)
        {
            TextFile.Write(path, content);
        }

        return ExitCodes.Success;
    }

    private static int Check(Dictionary<string, string> files)
    {
        if (files.All(file => File.Exists(file.Key) && TextFile.Read(file.Key) == file.Value))
        {
            return ExitCodes.Success;
        }

        Console.Error.WriteLine(OutdatedMessage);
        return ExitCodes.Outdated;
    }
}
