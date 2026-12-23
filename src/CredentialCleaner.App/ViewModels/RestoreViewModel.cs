using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Entscheidung zu einem Eintrag, der wiederhergestellt werden soll.</summary>
public sealed partial class RestoreChoice(CredentialId id, bool exists, ITexts texts) : ObservableObject
{
    private const string WithPassword = "Restore_WithPassword";
    private const string WithoutPassword = "Restore_WithoutPassword";
    private const string DetailPattern = "Restore_Detail";
    private const string NeededLabel = "Restore_PasswordNeeded";
    private const string OptionalLabel = "Restore_PasswordOptional";

    public CredentialId Id { get; } = id;

    public bool Exists { get; } = exists;

    public bool LacksPassword { get; } = id?.Type.Restorability() is Restorability.WithoutPassword;

    public string Title => Id.Target;

    public string Detail => texts.Format(
        DetailPattern,
        new EntryTexts(texts).TypeName(Id.Type),
        new EntryTexts(texts).User(Id),
        texts.Find(LacksPassword ? WithoutPassword : WithPassword));

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AsksPassword), nameof(IsBlocked), nameof(KeepExisting))]
    public partial bool Replace { get; set; }

    public bool KeepExisting
    {
        get => !Replace;
        set => Replace = !value;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsBlocked))]
    public partial string Password { get; set; } = string.Empty;

    public bool AsksPassword => LacksPassword && (!Exists || Replace);

    public string PasswordLabel => texts.Find(Exists ? NeededLabel : OptionalLabel);

    /// <summary>Ein vorhandenes Kennwort wird nie durch ein leeres ersetzt.</summary>
    public bool IsBlocked => Exists && Replace && LacksPassword && Password.Length == default;

    public RestoreItem ToItem() =>
        new(
            Id,
            Exists ? (Replace ? ConflictDecision.Replace : ConflictDecision.Keep) : null,
            AsksPassword && Password.Length > default(int) ? Password : null);
}

/// <summary>Die Nachfrage vor dem Wiederherstellen.</summary>
public sealed partial class RestoreViewModel : ObservableObject
{
    private const string OneExists = "Restore_OneExists";
    private const string ManyExist = "Restore_ManyExist";
    private const string OneNew = "Restore_OneNew";
    private const string ManyNew = "Restore_ManyNew";
    private const string Blocked = "Restore_Blocked";

    private readonly ITexts _texts;

    public RestoreViewModel(IEnumerable<BackedUpEntry> entries, ITexts texts)
    {
        _texts = texts;
        var choices = entries
            .Select(entry => new RestoreChoice(entry.Id, entry.State is not BackedUpState.Removed, texts))
            .ToList();
        Choices = choices;
        Existing = [.. choices.Where(choice => choice.Exists)];
        Missing = [.. choices.Where(choice => !choice.Exists)];
        choices.ForEach(choice => choice.PropertyChanged += OnChoiceChanged);
    }

    public IList<RestoreChoice> Choices { get; }

    public IList<RestoreChoice> Existing { get; }

    public IList<RestoreChoice> Missing { get; }

    /// <summary>Ohne Rückfrage geht es nur, wenn nichts ersetzt und kein Kennwort gebraucht wird.</summary>
    public bool NeedsDialog => Choices.Any(choice => choice.Exists || choice.LacksPassword);

    public string ExistingTitle => _texts.Count(OneExists, ManyExist, Existing.Count);

    public string MissingTitle => _texts.Count(OneNew, ManyNew, Missing.Count);

    public bool HasExisting => Existing.Count > default(int);

    public bool HasMissing => Missing.Count > default(int);

    public bool CanRestore => !Choices.Any(choice => choice.IsBlocked);

    public bool IsBlocked => !CanRestore;

    public string BlockedReason => Choices.FirstOrDefault(choice => choice.IsBlocked) is { } blocked
        ? _texts.Format(Blocked, blocked.Title)
        : string.Empty;

    /// <summary>Nur die Prüfung melden: Neue Listen würden beim Tippen das Kennwortfeld ersetzen.</summary>
    private void OnChoiceChanged(object? sender, PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(CanRestore));
        OnPropertyChanged(nameof(IsBlocked));
        OnPropertyChanged(nameof(BlockedReason));
    }
}
