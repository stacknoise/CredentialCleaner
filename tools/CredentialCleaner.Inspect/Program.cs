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

    private const string Usage =
        "Liest den Anmeldespeicher dieses Windows-Kontos, nur im Testkonto verwenden.\n"
        + "Start: dotnet run --project tools/CredentialCleaner.Inspect -- --read-store\n"
        + "Die Ausgabe enthält Ziele und Benutzernamen. Nicht weitergeben.";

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

        var result = await CreateAnalysis().ExecuteAsync(new CleanerSettings(), CancellationToken.None);
        return result.Match(Show, Report);
    }

    private static AnalyzeCredentials CreateAnalysis() =>
        new(
            new CompositeCredentialStore([new Win32CredentialStore(), new WebVaultStore()]),
            new DnsHostResolver(),
            new RegistryInstalledPrograms(),
            new KnownTargetsCatalog(),
            TimeProvider.System);

    private static int Show(AnalysisReport report)
    {
        Console.WriteLine(ReportFormatter.Format(report));
        return Success;
    }

    private static int Report(ErrorCode error)
    {
        Console.Error.WriteLine(Failure + error);
        return Failed;
    }
}
