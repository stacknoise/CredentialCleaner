using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CredentialCleaner.Analyzers.Tests;

/// <summary>Schwellen, wie sie sonst aus der .editorconfig kommen.</summary>
internal sealed record LineLimits(int Method, int Type)
{
    private const string EditorConfig = ".editorconfig";
    private const char Assignment = '=';

    public const string MethodKey = "credentialcleaner_max_method_lines";
    public const string TypeKey = "credentialcleaner_max_type_lines";

    /// <summary>Die Schwellen, die auch für den Build gelten.</summary>
    public static LineLimits FromRepository() => new(ReadLimit(MethodKey), ReadLimit(TypeKey));

    private static int ReadLimit(string key) =>
        int.Parse(
            File.ReadLines(RepositoryPath.Of(EditorConfig)).Single(line => line.StartsWith(key, StringComparison.Ordinal))
                .Split(Assignment).Last(),
            CultureInfo.InvariantCulture);
}

internal sealed class LineLimitOptionsProvider(LineLimits limits) : AnalyzerConfigOptionsProvider
{
    private readonly LineLimitOptions _options = new(limits);

    public override AnalyzerConfigOptions GlobalOptions => _options;

    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => _options;

    public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => _options;
}

internal sealed class LineLimitOptions(LineLimits limits) : AnalyzerConfigOptions
{
    public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value)
    {
        value = key switch
        {
            LineLimits.MethodKey => limits.Method.ToString(CultureInfo.InvariantCulture),
            LineLimits.TypeKey => limits.Type.ToString(CultureInfo.InvariantCulture),
            _ => null,
        };
        return value is not null;
    }
}
