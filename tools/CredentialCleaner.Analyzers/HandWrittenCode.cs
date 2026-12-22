namespace CredentialCleaner.Analyzers;

/// <summary>
/// Entscheidet, welcher Code den Regeln unterliegt. Eine Markierung als erzeugter Code genügt nicht,
/// sonst ließen sich die Regeln mit einem Kommentar oder Attribut abschalten.
/// </summary>
internal static class HandWrittenCode
{
    /// <summary>Steht in der .editorconfig und gilt damit nur für Dateien im Repository.</summary>
    private const string RepositoryKey = "credentialcleaner_max_method_lines";

    private const char WindowsSeparator = '\\';
    private const char Separator = '/';
    private const string BuildOutput = "/obj/";

    public static bool Includes(SyntaxTree tree, AnalyzerOptions options, bool isMarkedAsGenerated) =>
        !isMarkedAsGenerated || (IsInRepository(tree, options) && !IsBuildOutput(tree));

    private static bool IsInRepository(SyntaxTree tree, AnalyzerOptions options) =>
        options.AnalyzerConfigOptionsProvider.GetOptions(tree).TryGetValue(RepositoryKey, out _);

    private static bool IsBuildOutput(SyntaxTree tree) =>
        tree.FilePath.Replace(WindowsSeparator, Separator).Contains(BuildOutput);
}
