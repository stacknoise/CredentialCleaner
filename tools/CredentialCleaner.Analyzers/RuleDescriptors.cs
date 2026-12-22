using Microsoft.CodeAnalysis;

namespace CredentialCleaner.Analyzers;

/// <summary>Einzige Stelle für Kennung und Text der eigenen Coderegeln.</summary>
internal static class RuleDescriptors
{
    private const string Category = "Coderegeln";

    public static readonly DiagnosticDescriptor LiteralInMethod = new(
        "CC0001",
        "Kein Literal in Methoden",
        "Das Literal {0} gehört in eine benannte Konstante, Einstellung oder Ressource",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: WellKnownDiagnosticTags.NotConfigurable);

    public static readonly DiagnosticDescriptor MethodTooLong = new(
        "CC0002",
        "Methode zu lang",
        "Die Methode hat {0} Zeilen, erlaubt sind {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: WellKnownDiagnosticTags.NotConfigurable);

    public static readonly DiagnosticDescriptor TypeTooLong = new(
        "CC0003",
        "Typ zu lang",
        "Der Typ hat {0} Zeilen, erlaubt sind {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: WellKnownDiagnosticTags.NotConfigurable);

    public static readonly DiagnosticDescriptor SuppressionInCode = new(
        "CC0004",
        "Keine Unterdrückung im Code",
        "Regeln werden nicht im Code unterdrückt, sondern eingehalten",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: WellKnownDiagnosticTags.NotConfigurable);
}
