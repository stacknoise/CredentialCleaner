namespace CredentialCleaner.Domain;

/// <summary>Ein Befund einer Regel zu einem Eintrag.</summary>
/// <param name="Entry">Betroffener Eintrag.</param>
/// <param name="Rule">Regel, die den Befund begründet.</param>
/// <param name="IsPreselected">Ob der Eintrag zum Löschen vorausgewählt wird.</param>
/// <param name="SameAs">Bei Duplikaten der Eintrag, dem dieser gleicht.</param>
public sealed record Finding(CredentialId Entry, RuleId Rule, bool IsPreselected, CredentialId? SameAs = null);
