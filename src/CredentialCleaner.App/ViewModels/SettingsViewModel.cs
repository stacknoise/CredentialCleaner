using CommunityToolkit.Mvvm.ComponentModel;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Jede Änderung wird sofort gespeichert.</summary>
public sealed partial class SettingsViewModel(
    Session session,
    SettingsActions actions,
    ITexts texts) : ObservableObject
{
    private const string ThemeName = "Theme_";
    private const string ThemeHelp = "ThemeHelp_";
    private const string Remove = "Settings_RemoveExclusion";

    private CleanerSettings Current => session.Settings.Match(value => value, _ => new CleanerSettings());

    public bool CanEdit => session.Settings.IsSuccess;

    public bool IsReadOnly => !CanEdit;

    public string Failure { get; private set; } = string.Empty;

    public bool HasFailed => Failure.Length > default(int);

    /// <summary>Die Listen bleiben dieselben, sonst verlöre die Auswahlliste ihre Auswahl.</summary>
    public SettingsChoices Months { get; } = SettingsChoices.ForMonths(
        texts, session.Settings.Match(value => value.OutdatedAfterMonths, _ => CleanerSettings.DefaultOutdatedAfterMonths));

    public SettingsChoices Days { get; } = SettingsChoices.ForDays(
        texts, session.Settings.Match(value => value.RetentionDays, _ => CleanerSettings.DefaultRetentionDays));

    public bool CheckReachability
    {
        get => IsEnabled(RuleId.Unreachable);
        set => Toggle(RuleId.Unreachable, value);
    }

    public bool FindDuplicates
    {
        get => IsEnabled(RuleId.Duplicate);
        set => Toggle(RuleId.Duplicate, value);
    }

    public bool FindOrphaned
    {
        get => IsEnabled(RuleId.Orphaned);
        set => Toggle(RuleId.Orphaned, value);
    }

    public bool PreselectBackup
    {
        get => Current.PreselectBackup;
        set => Change(Current with { PreselectBackup = value });
    }

    public int MonthsIndex
    {
        get => Months.IndexOf(Current.OutdatedAfterMonths);
        set => Pick(Months, value, months => Current with { OutdatedAfterMonths = months });
    }

    public int DaysIndex
    {
        get => Days.IndexOf(Current.RetentionDays);
        set => Pick(Days, value, days => Current with { RetentionDays = days });
    }

    public string FolderLocation => actions.Folder.Location;

    public IList<ThemeOption> Themes =>
    [
        .. Enum.GetValues<ThemeChoice>().Select(choice => new ThemeOption(
            choice, texts.Find(ThemeName + choice), texts.Find(ThemeHelp + choice), choice == Current.Theme, Choose)),
    ];

    public IList<ExclusionLine> Exclusions =>
    [
        .. Current.ExcludedTargets.Order(StringComparer.OrdinalIgnoreCase)
            .Select(pattern => new ExclusionLine(pattern, texts.Format(Remove, pattern), Delete)),
    ];

    public bool HasNoExclusions => Current.ExcludedTargets.IsEmpty;

    [ObservableProperty]
    public partial string Draft { get; set; } = string.Empty;

    public void AddExclusion()
    {
        var pattern = Draft.Trim();
        if (pattern.Length > default(int))
        {
            Draft = string.Empty;
            Change(Current with { ExcludedTargets = Current.ExcludedTargets.Add(pattern) });
        }
    }

    public async Task ChangeFolderAsync()
    {
        if (CanEdit && await actions.Dialogs.PickFolderAsync() is { } folder)
        {
            var result = await session.ExclusiveAsync(() => actions.Move.ExecuteAsync(folder, CancellationToken.None));
            Apply(result);
        }
    }

    private bool IsEnabled(RuleId rule) => !Current.DisabledRules.Contains(rule);

    private void Toggle(RuleId rule, bool enabled)
    {
        var disabled = Current.DisabledRules;
        Change(Current with { DisabledRules = enabled ? disabled.Remove(rule) : disabled.Add(rule) });
    }

    private void Pick(SettingsChoices choices, int index, Func<int, CleanerSettings> change)
    {
        if (index >= default(int) && index < choices.Values.Count)
        {
            Change(change(choices.Values[index]));
        }
    }

    private void Choose(ThemeChoice choice)
    {
        if (choice == Current.Theme)
        {
            return;
        }

        actions.Appearance.Apply(choice);
        Change(Current with { Theme = choice });
    }

    private void Delete(string pattern) =>
        Change(Current with { ExcludedTargets = Current.ExcludedTargets.Remove(pattern) });

    private void Change(CleanerSettings value)
    {
        // Gespeichert wird nur, was sich ändert, und nie über eine unlesbare Datei.
        if (CanEdit && value != Current)
        {
            Apply(actions.Save.ExecuteAsync(value, CancellationToken.None).GetAwaiter().GetResult());
        }
    }

    private void Apply(Result<CleanerSettings> result)
    {
        Failure = result.Match(_ => string.Empty, new EntryTexts(texts).ErrorText);
        result.Match(
            saved =>
            {
                session.Use(saved);
                return true;
            },
            _ => false);
        OnPropertyChanged(string.Empty);
    }
}

/// <summary>Was die Einstellungen auslösen können.</summary>
public sealed record SettingsActions(
    SaveSettings Save,
    ChangeDataFolder Move,
    IDataFolder Folder,
    IFileDialogs Dialogs,
    IAppearance Appearance);
