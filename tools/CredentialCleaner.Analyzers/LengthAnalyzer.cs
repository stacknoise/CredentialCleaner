using System.Collections.Immutable;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace CredentialCleaner.Analyzers;

/// <summary>
/// Meldet zu lange Methoden und Typen. Gezählt wird von der Signatur bis zur letzten Zeile,
/// ohne Attribute und Dokumentationskommentar.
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
        SyntaxKind.IndexerDeclaration);

    private static readonly ImmutableArray<SyntaxKind> TypeKinds = ImmutableArray.Create(
        SyntaxKind.ClassDeclaration,
        SyntaxKind.StructDeclaration,
        SyntaxKind.RecordDeclaration,
        SyntaxKind.RecordStructDeclaration,
        SyntaxKind.InterfaceDeclaration);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(RuleDescriptors.MethodTooLong, RuleDescriptors.TypeTooLong);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(
            node => ReportIfTooLong(node, RuleDescriptors.MethodTooLong, MaxMethodLinesKey), MethodKinds);
        context.RegisterSyntaxNodeAction(
            node => ReportIfTooLong(node, RuleDescriptors.TypeTooLong, MaxTypeLinesKey), TypeKinds);
    }

    private static void ReportIfTooLong(SyntaxNodeAnalysisContext context, DiagnosticDescriptor rule, string limitKey)
    {
        var declaration = WithoutAttributes(context.Node);
        var lines = CountLines(declaration);
        var limit = ReadLimit(context, limitKey);
        if (lines > limit)
        {
            context.ReportDiagnostic(Diagnostic.Create(rule, declaration, lines, limit));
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
    private static int ReadLimit(SyntaxNodeAnalysisContext context, string key)
    {
        var options = context.Options.AnalyzerConfigOptionsProvider.GetOptions(context.Node.SyntaxTree);
        options.TryGetValue(key, out var configured);
        int.TryParse(configured, NumberStyles.None, CultureInfo.InvariantCulture, out var limit);
        return limit;
    }
}
