using System.Globalization;
using Microsoft.CodeAnalysis.Text;

namespace CredentialCleaner.Analyzers;

/// <summary>
/// Meldet zu lange Methoden und Typen. Gezählt wird von der Signatur bis zur letzten Zeile,
/// ohne Attribute und Dokumentationskommentar. Teile eines partiellen Typs zählen zusammen.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LengthAnalyzer : DiagnosticAnalyzer
{
    private const string MaxMethodLinesKey = "credentialcleaner_max_method_lines";
    private const string MaxTypeLinesKey = "credentialcleaner_max_type_lines";

    /// <summary>Die Differenz zweier Zeilennummern zählt die erste Zeile nicht mit.</summary>
    private const int FirstLine = 1;

    private static readonly ImmutableArray<SyntaxKind> MethodKinds = ImmutableArray.Create(
        SyntaxKind.MethodDeclaration,
        SyntaxKind.ConstructorDeclaration,
        SyntaxKind.DestructorDeclaration,
        SyntaxKind.OperatorDeclaration,
        SyntaxKind.ConversionOperatorDeclaration,
        SyntaxKind.LocalFunctionStatement,
        SyntaxKind.PropertyDeclaration,
        SyntaxKind.IndexerDeclaration,
        SyntaxKind.AddAccessorDeclaration,
        SyntaxKind.RemoveAccessorDeclaration,
        SyntaxKind.SimpleLambdaExpression,
        SyntaxKind.ParenthesizedLambdaExpression,
        SyntaxKind.AnonymousMethodExpression);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(RuleDescriptors.MethodTooLong, RuleDescriptors.TypeTooLong);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(
            GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(ReportLongMethod, MethodKinds);
        context.RegisterSymbolAction(ReportLongType, SymbolKind.NamedType);
    }

    private static void ReportLongMethod(SyntaxNodeAnalysisContext context)
    {
        if (!HandWrittenCode.Includes(context.Node.SyntaxTree, context.Options, context.IsGeneratedCode))
        {
            return;
        }

        var method = WithoutAttributes(context.Node);
        var limit = ReadLimit(context.Options, context.Node.SyntaxTree, MaxMethodLinesKey);
        if (CountLines(method) > limit)
        {
            context.ReportDiagnostic(
                Diagnostic.Create(RuleDescriptors.MethodTooLong, method, CountLines(method), limit));
        }
    }

    private static void ReportLongType(SymbolAnalysisContext context)
    {
        var parts = context.Symbol.DeclaringSyntaxReferences
            .Where(part => HandWrittenCode.Includes(part.SyntaxTree, context.Options, isMarkedAsGenerated: true))
            .Select(part => WithoutAttributes(part.GetSyntax(context.CancellationToken)))
            .ToImmutableArray();
        if (parts.IsEmpty)
        {
            return;
        }

        var lines = parts.Sum(CountLines);
        var limit = ReadLimit(context.Options, parts.First().SourceTree!, MaxTypeLinesKey);
        if (lines > limit)
        {
            context.ReportDiagnostic(Diagnostic.Create(RuleDescriptors.TypeTooLong, parts.First(), lines, limit));
        }
    }

    private static Location WithoutAttributes(SyntaxNode node)
    {
        var start = node.ChildNodesAndTokens().First(child => !child.IsKind(SyntaxKind.AttributeList)).SpanStart;
        return Location.Create(node.SyntaxTree, TextSpan.FromBounds(start, node.Span.End));
    }

    private static int CountLines(Location location)
    {
        var span = location.GetLineSpan();
        return span.EndLinePosition.Line - span.StartLinePosition.Line + FirstLine;
    }

    /// <summary>Fehlt die Schwelle in der .editorconfig, gilt 0. Dann fällt jeder Code auf statt keiner.</summary>
    private static int ReadLimit(AnalyzerOptions options, SyntaxTree tree, string key)
    {
        options.AnalyzerConfigOptionsProvider.GetOptions(tree).TryGetValue(key, out var configured);
        int.TryParse(configured, NumberStyles.None, CultureInfo.InvariantCulture, out var limit);
        return limit;
    }
}
