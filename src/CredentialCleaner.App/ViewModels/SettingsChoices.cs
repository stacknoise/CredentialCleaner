using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Werte, die die Einstellungen zur Auswahl anbieten.</summary>
public sealed record SettingsChoices(IList<int> Values, IList<string> Labels)
{
    private const string MonthsPrefix = "Months_";
    private const string DaysPrefix = "Days_";

    private static readonly int[] Months = [6, CleanerSettings.DefaultOutdatedAfterMonths, 24, 36];
    private static readonly int[] Days = [30, CleanerSettings.DefaultRetentionDays, 365, 0];

    public static SettingsChoices ForMonths(ITexts texts, int current) =>
        Create(texts, MonthsPrefix, Months, current);

    public static SettingsChoices ForDays(ITexts texts, int current) =>
        Create(texts, DaysPrefix, Days, current);

    public int IndexOf(int value) => Values.ToList().IndexOf(value);

    /// <summary>Ein von Hand gesetzter Wert bleibt wählbar.</summary>
    private static SettingsChoices Create(ITexts texts, string prefix, int[] offered, int current)
    {
        var values = offered.Contains(current) ? offered : [.. offered, current];
        return new SettingsChoices(
            values,
            [.. values.Select(value => offered.Contains(value)
                ? texts.Find(prefix + value)
                : texts.Format(prefix + nameof(Other), value))]);
    }

    private const string Other = nameof(Other);
}

/// <summary>Ein Theme zur Auswahl.</summary>
public sealed record ThemeOption(ThemeChoice Choice, string Name, string Help, bool IsChosen, Action<ThemeChoice> Choose)
{
    public void Pick() => Choose(Choice);
}

/// <summary>Eine eigene Ausnahme.</summary>
public sealed record ExclusionLine(string Pattern, string RemoveName, Action<string> Delete)
{
    public void Remove() => Delete(Pattern);
}
