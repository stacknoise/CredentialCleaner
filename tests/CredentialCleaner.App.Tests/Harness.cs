using CredentialCleaner.App.ViewModels;
using CredentialCleaner.Application;
using CredentialCleaner.Core.Tests;
using CredentialCleaner.Core.Tests.Application;
using CredentialCleaner.Domain;
using CredentialCleaner.Storage;

namespace CredentialCleaner.App.Tests;

/// <summary>Die Seitenlogik, verdrahtet wie in der App, mit Speichern im Arbeitsspeicher.</summary>
internal sealed class Harness : IDisposable
{
    private readonly TemporaryFolder _temporary = new();
    private readonly AuditedCredentialStore _store;
    private readonly BackupWriter _writer;

    public Harness(params CredentialEntry[] entries)
    {
        Inner = new InMemoryCredentialStore(entries);
        _store = new AuditedCredentialStore(
            new DatePreservingCredentialStore(Inner, new InMemoryDates()), Log, Clock);
        _writer = new BackupWriter(_store, Backups, Sealer, Log, Clock);
        Session = new Session(Result.Success(new CleanerSettings()));
        Runner = new AnalysisRunner(Session, Analysis(), Clock);
    }

    public static CredentialEntry Orphaned { get; } =
        CredentialEntryBuilder.Entry("Sample Suite key", lastWritten: CredentialEntryBuilder.Recent);

    public static CredentialEntry OldServer { get; } = CredentialEntryBuilder.Entry(
        "TERMSRV/alpha.example.test", CredentialType.DomainPassword, lastWritten: CredentialEntryBuilder.Old);

    public static CredentialEntry Vendor { get; } =
        CredentialEntryBuilder.Entry("vendor/license", lastWritten: CredentialEntryBuilder.Recent);

    public static ITexts Texts { get; } = new ResourceFileTexts();

    public InMemoryCredentialStore Inner { get; }

    public InMemoryBackups Backups { get; } = new();

    public InMemoryAuditLog Log { get; } = new();

    public RecordingNavigator Navigator { get; } = new();

    public FixedDialogs Dialogs { get; } = new();

    public RecordingAppearance Appearance { get; } = new();

    public Session Session { get; }

    public AnalysisRunner Runner { get; }

    public string Folder => _temporary.Path;

    private static FixedClock Clock { get; } = new();

    private static BackupSealer Sealer { get; } = new(new ReversingProtector());

    public static async Task<Harness> Analyzed()
    {
        var harness = new Harness(Orphaned, OldServer, Vendor);
        await harness.Runner.StartAsync();
        return harness;
    }

    public OverviewViewModel Overview() => new(Session, Runner, BackupList(), Texts, Navigator);

    public EntriesViewModel Entries() => new(Session, Texts, Navigator);

    public CleanupViewModel Cleanup() =>
        new(Session, new CleanUpCredentials(_store, _writer, Log, new FixedFacts(), Clock), Texts, Navigator);

    public BackupsViewModel BackupPage() =>
        new(
            Session,
            BackupList(),
            new RestoreCredentials(_store, Backups, _writer, Sealer),
            new DeleteBackup(Backups),
            Texts);

    public AuditLogViewModel AuditPage() =>
        new(
            Session,
            new ReadAuditLog(Log),
            new ExportAuditLog(Log, new CsvAuditExporter()),
            new DataFolder(Folder),
            Dialogs,
            Texts);

    public SettingsViewModel SettingsPage()
    {
        var repository = new SettingsRepository(Folder);
        var data = new DataFolder(Folder);
        var actions = new SettingsActions(
            new SaveSettings(repository), new ChangeDataFolder(data, repository), data, Dialogs, Appearance);
        return new SettingsViewModel(Session, actions, Texts);
    }

    public TermsViewModel Terms(INoticeCatalog notices) =>
        new(Session, new SaveSettings(new SettingsRepository(Folder)), new ListThirdPartyNotices(notices), Texts);

    public void Dispose() => _temporary.Dispose();

    private AnalyzeCredentials Analysis() =>
        new(_store, new RecordingHostResolver(), new FixedFacts(), new FixedFacts(), Log, Clock);

    private ListBackups BackupList() => new(Backups, _store, Log);
}
