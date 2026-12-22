using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CredentialCleaner.Analyzers.Tests;

/// <summary>Führt alle eigenen Coderegeln auf Quelltext aus.</summary>
internal static class AnalyzerRunner
{
    private const string AssemblyName = "Sample";
    private const string SourcePath = "C:/repo/src/Sample.cs";
    private const string TrustedAssembliesKey = "TRUSTED_PLATFORM_ASSEMBLIES";

    private static readonly ImmutableArray<DiagnosticAnalyzer> Analyzers =
        [new LiteralInMethodAnalyzer(), new LengthAnalyzer(), new SuppressionInCodeAnalyzer()];

    private static readonly ImmutableArray<MetadataReference> References =
        [.. ReadTrustedAssemblies().Select(path => MetadataReference.CreateFromFile(path))];

    public static async Task<string[]> FindViolationsAsync(string source, LineLimits limits, string path = SourcePath)
    {
        var compilation = CSharpCompilation.Create(
            AssemblyName,
            [CSharpSyntaxTree.ParseText(source, path: path)],
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var options = new AnalyzerOptions([], new LineLimitOptionsProvider(limits));
        var diagnostics = await compilation
            .WithAnalyzers(Analyzers, options)
            .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken);
        return [.. diagnostics.Select(diagnostic => diagnostic.Id)];
    }

    private static string[] ReadTrustedAssemblies() =>
        ((string)AppContext.GetData(TrustedAssembliesKey)!).Split(Path.PathSeparator);
}
