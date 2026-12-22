namespace CredentialCleaner.Notices;

/// <summary>Vereinheitlicht Zeilenenden und Leerraum, damit der Vergleich auf jedem Rechner gleich ausfällt.</summary>
internal static class TextFile
{
    public const char LineFeed = '\n';

    public static string Read(string path) =>
        string.Join(LineFeed, File.ReadLines(path).Select(line => line.TrimEnd())).Trim();

    public static void Write(string path, string content) => File.WriteAllText(path, content + LineFeed);
}
