namespace CredentialCleaner.Analyzers.Tests;

/// <summary>Der Analyzer kann sich im Build nicht selbst prüfen, deshalb geschieht es hier.</summary>
public sealed class AnalyzerSourceTests
{
    private const string AnalyzerProject = "tools/CredentialCleaner.Analyzers";
    private const string SourcePattern = "*.cs";

    private static readonly string SourceDirectory = RepositoryPath.Of(AnalyzerProject);
    private static readonly LineLimits ProjectLimits = LineLimits.FromRepository();

    public static TheoryData<string> SourceFiles =>
        [.. Directory.EnumerateFiles(SourceDirectory, SourcePattern).Select(path => Path.GetFileName(path))];

    [Theory]
    [MemberData(nameof(SourceFiles))]
    public async Task Analyzer_follows_its_own_rules(string fileName)
    {
        var path = Path.Combine(SourceDirectory, fileName);
        var source = await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken);

        Assert.Empty(await AnalyzerRunner.FindViolationsAsync(source, ProjectLimits));
    }
}
