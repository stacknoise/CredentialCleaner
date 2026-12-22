using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CredentialCleaner.Analyzers;

/// <summary>Meldet <c>#pragma warning disable</c> und Attribute, die eine Regel unterdrücken.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SuppressionInCodeAnalyzer : DiagnosticAnalyzer
{
    private static readonly ImmutableHashSet<string> SuppressionAttributes = ImmutableHashSet.Create(
        "System.Diagnostics.CodeAnalysis.SuppressMessageAttribute",
        "System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessageAttribute");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(RuleDescriptors.SuppressionInCode);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxTreeAction(ReportPragmas);
        context.RegisterSyntaxNodeAction(ReportAttribute, SyntaxKind.Attribute);
    }

    private static void ReportPragmas(SyntaxTreeAnalysisContext context)
    {
        var pragmas = context.Tree.GetRoot(context.CancellationToken)
            .DescendantNodes(descendIntoTrivia: true)
            .OfType<PragmaWarningDirectiveTriviaSyntax>()
            .Where(pragma => pragma.DisableOrRestoreKeyword.IsKind(SyntaxKind.DisableKeyword));
        foreach (var pragma in pragmas)
        {
            context.ReportDiagnostic(Diagnostic.Create(RuleDescriptors.SuppressionInCode, pragma.GetLocation()));
        }
    }

    private static void ReportAttribute(SyntaxNodeAnalysisContext context)
    {
        var type = context.SemanticModel.GetTypeInfo(context.Node, context.CancellationToken).Type;
        if (type is not null && SuppressionAttributes.Contains(type.ToDisplayString()))
        {
            context.ReportDiagnostic(Diagnostic.Create(RuleDescriptors.SuppressionInCode, context.Node.GetLocation()));
        }
    }
}
