using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using CredentialCleaner.Storage;
using CredentialCleaner.Windows;

namespace CredentialCleaner.Inspect;

/// <summary>Liest den Anmeldespeicher des angemeldeten Kontos und zeigt die Befunde. Nur lesend.</summary>
internal static class Program
{
    /// <summary>Ohne diesen Schalter wird nichts gelesen.</summary>
    private const string ReadStoreOption = "--read-store";

    /// <summary>Nur Anzahlen, ohne Ziele und Benutzernamen, zum Weitergeben.</summary>
    private const string CountsOption = "--counts";

    private const string Usage =
        "Liest den Anmeldespeicher dieses Windows-Kontos, nur im Testkonto verwenden.\n"
        + "Start: dotnet run --project tools/CredentialCleaner.Inspect -- --read-store\n"
        + "Die Ausgabe enthält Ziele und Benutzernamen. Nicht weitergeben.\n"
        + "Nur Anzahlen zeigt zusätzlich --counts.";

    private const string Failure = "Die Analyse ist gescheitert: ";
    private const int Success = 0;
    private const int Failed = 1;

    private static async Task<int> Main(string[] args)
    {
        if (!args.Contains(ReadStoreOption))
        {
            Console.WriteLine(Usage);
            return Failed;
        }

        var result = await CreateAnalysis().ExecuteAsync(new CleanerSettings(), progress: null, CancellationToken.None);
        Func<AnalysisReport, string> format =
            args.Contains(CountsOption) ? ReportSummary.Format : ReportFormatter.Format;
        return result.Match(report => Show(format(report)), Report);
    }

    private static AnalyzeCredentials CreateAnalysis() =>
        new(
            new CompositeCredentialStore([new Win32CredentialStore(), new WebVaultStore()]),
            new DnsHostResolver(),
            new RegistryInstalledPrograms(),
            new KnownTargetsCatalog(),
            new NoAuditLog(),
            TimeProvider.System);

    private static int Show(string text)
    {
        Console.WriteLine(text);
        return Success;
    }

    private static int Report(ErrorCode error)
    {
        Console.Error.WriteLine(Failure + error);
        return Failed;
    }
}
