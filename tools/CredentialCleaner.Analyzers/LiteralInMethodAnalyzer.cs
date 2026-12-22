using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CredentialCleaner.Analyzers;

/// <summary>Meldet Zahlen, Zeichenketten und Zeichen in Methodenrümpfen.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LiteralInMethodAnalyzer : DiagnosticAnalyzer
{
    private static readonly ImmutableArray<SyntaxKind> LiteralKinds = ImmutableArray.Create(
        SyntaxKind.NumericLiteralExpression,
        SyntaxKind.StringLiteralExpression,
        SyntaxKind.Utf8StringLiteralExpression,
        SyntaxKind.CharacterLiteralExpression,
        SyntaxKind.InterpolatedStringText,
        SyntaxKind.InterpolationFormatClause);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(RuleDescriptors.LiteralInMethod);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(ReportLiteral, LiteralKinds);
    }

    private static void ReportLiteral(SyntaxNodeAnalysisContext context)
    {
        if (IsInMethodBody(context.Node))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                RuleDescriptors.LiteralInMethod,
                context.Node.GetLocation(),
                context.Node.ToString()));
        }
    }

    private static bool IsInMethodBody(SyntaxNode literal) =>
        literal.Ancestors()
            .TakeWhile(ancestor => ancestor is not AttributeSyntax)
            .Any(IsExecutableCode);

    private static bool IsExecutableCode(SyntaxNode node) =>
        node is BlockSyntax
            or ArrowExpressionClauseSyntax
            or AnonymousFunctionExpressionSyntax
            or ConstructorInitializerSyntax
            or PrimaryConstructorBaseTypeSyntax
            or GlobalStatementSyntax;
}
