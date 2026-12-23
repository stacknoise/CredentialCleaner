using System.Collections.Immutable;

namespace CredentialCleaner.Domain;

/// <summary>Auswahl des Aussehens. <see cref="System"/> folgt dem Windows-Modus.</summary>
public enum ThemeChoice
{
    System,
    Fjord,
    Graphit,
    Sand,
}

/// <summary>Einstellbare Werte.</summary>
public sealed record CleanerSettings
{
    public const int DefaultOutdatedAfterMonths = 12;

    public const int DefaultRetentionDays = 90;

    private readonly ImmutableHashSet<string> _excludedTargets =
        ImmutableHashSet.Create<string>(StringComparer.OrdinalIgnoreCase);

    public int OutdatedAfterMonths { get; init; } = DefaultOutdatedAfterMonths;

    /// <summary>So lange bleiben Sicherungen und Protokolleinträge erhalten.</summary>
    public int RetentionDays { get; init; } = DefaultRetentionDays;

    public ThemeChoice Theme { get; init; }

    /// <summary>Ob den Bedingungen für die Microsoft-Bestandteile zugestimmt wurde.</summary>
    public bool TermsAccepted { get; init; }

    /// <summary>Ob die Sicherung vor einer Bereinigung vorausgewählt ist.</summary>
    public bool PreselectBackup { get; init; } = true;

    /// <summary>Selbst gewählter Ordner für Sicherungen und Protokoll, sonst der Standardordner.</summary>
    public string? DataFolder { get; init; }

    public ImmutableHashSet<RuleId> DisabledRules { get; init; } = [];

    /// <summary>Eigene Ausnahmen: Ziele, die nie vorgeschlagen werden. Groß- und Kleinschreibung zählt nicht.</summary>
    public ImmutableHashSet<string> ExcludedTargets
    {
        get => _excludedTargets;
        init => _excludedTargets = value.WithComparer(StringComparer.OrdinalIgnoreCase);
    }
}
