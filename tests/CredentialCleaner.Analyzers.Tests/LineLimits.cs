using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CredentialCleaner.Analyzers.Tests;

/// <summary>Schwellen, wie sie sonst aus der .editorconfig kommen.</summary>
internal sealed record LineLimits(int Method, int Type);

internal sealed class LineLimitOptionsProvider(LineLimits limits) : AnalyzerConfigOptionsProvider
{
    private readonly LineLimitOptions _options = new(limits);

    public override AnalyzerConfigOptions GlobalOptions => _options;

    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => _options;

    public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => _options;
}

internal sealed class LineLimitOptions(LineLimits limits) : AnalyzerConfigOptions
{
    private const string MethodKey = "credentialcleaner_max_method_lines";
    private const string TypeKey = "credentialcleaner_max_type_lines";

    public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value)
    {
        value = key switch
        {
            MethodKey => limits.Method.ToString(CultureInfo.InvariantCulture),
            TypeKey => limits.Type.ToString(CultureInfo.InvariantCulture),
            _ => null,
        };
        return value is not null;
    }
}
