namespace CredentialCleaner.Analyzers;

/// <summary>Meldet Direktiven und Attribute, die eine Regel oder die Nullprüfung abschalten.</summary>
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
        context.ConfigureGeneratedCodeAnalysis(
            GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxTreeAction(ReportDirectives);
        context.RegisterSyntaxNodeAction(ReportAttribute, SyntaxKind.Attribute);
    }

    private static void ReportDirectives(SyntaxTreeAnalysisContext context)
    {
        if (!HandWrittenCode.Includes(context.Tree, context.Options, context.IsGeneratedCode))
        {
            return;
        }

        var directives = context.Tree.GetRoot(context.CancellationToken)
            .DescendantNodes(descendIntoTrivia: true)
            .OfType<DirectiveTriviaSyntax>()
            .Where(DisablesCheck);
        foreach (var directive in directives)
        {
            context.ReportDiagnostic(Diagnostic.Create(RuleDescriptors.SuppressionInCode, directive.GetLocation()));
        }
    }

    private static bool DisablesCheck(DirectiveTriviaSyntax directive) => directive switch
    {
        PragmaWarningDirectiveTriviaSyntax pragma => pragma.DisableOrRestoreKeyword.IsKind(SyntaxKind.DisableKeyword),
        NullableDirectiveTriviaSyntax nullable => nullable.SettingToken.IsKind(SyntaxKind.DisableKeyword),
        _ => false,
    };

    private static void ReportAttribute(SyntaxNodeAnalysisContext context)
    {
        var type = context.SemanticModel.GetTypeInfo(context.Node, context.CancellationToken).Type;
        if (type is not null
            && SuppressionAttributes.Contains(type.ToDisplayString())
            && HandWrittenCode.Includes(context.Node.SyntaxTree, context.Options, context.IsGeneratedCode))
        {
            context.ReportDiagnostic(Diagnostic.Create(RuleDescriptors.SuppressionInCode, context.Node.GetLocation()));
        }
    }
}
