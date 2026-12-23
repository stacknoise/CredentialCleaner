using System.Reflection;
using CredentialCleaner.App.Services;
using CredentialCleaner.App.ViewModels;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using CredentialCleaner.Storage;

namespace CredentialCleaner.App.Composition;

/// <summary>Einzige Stelle, an der konkrete Klassen verknüpft werden.</summary>
internal sealed class CompositionRoot
{
    private const string NoticesResource = "ThirdPartyNotices.json";

    private readonly SettingsRepository _settings;
    private readonly DataFolder _data;
    private readonly AuditLog _log;
    private readonly BackupRepository _backups;
    private readonly AuditedCredentialStore _store;
    private readonly BackupSealer _sealer;
    private readonly BackupWriter _writer;

    public CompositionRoot()
    {
        Platform = PlatformSetup.Create();
        _settings = new SettingsRepository(Platform.DataFolder);
        var loaded = _settings.Load();
        _data = new DataFolder(Platform.DataFolder, loaded.Match(value => value.DataFolder, _ => null));
        _log = new AuditLog(_data);
        _backups = new BackupRepository(_data);
        _store = new AuditedCredentialStore(
            new DatePreservingCredentialStore(Platform.Store, new WrittenDates(_data)), _log, Clock);
        _sealer = new BackupSealer(Platform.Protector);
        _writer = new BackupWriter(_store, _backups, _sealer, _log, Clock);
        Session = new Session(loaded);
        Runner = new AnalysisRunner(Session, CreateAnalysis(), Clock);
    }

    public PlatformServices Platform { get; }

    public Session Session { get; }

    public AnalysisRunner Runner { get; }

    public ITexts Texts { get; } = new ResourceTexts();

    private static TimeProvider Clock => TimeProvider.System;

    public PurgeExpired CreatePurge() => new(_backups, _log, Clock);

    public OverviewViewModel CreateOverview(INavigator navigator) =>
        new(Session, Runner, CreateBackupList(), Texts, navigator);

    public EntriesViewModel CreateEntries(INavigator navigator) => new(Session, Texts, navigator);

    public CleanupViewModel CreateCleanup(INavigator navigator) =>
        new(
            Session,
            new CleanUpCredentials(_store, _writer, _log, new KnownTargetsCatalog(), Clock),
            Texts,
            navigator);

    public BackupsViewModel CreateBackups() =>
        new(
            Session,
            CreateBackupList(),
            new RestoreCredentials(_store, _backups, _writer, _sealer),
            new DeleteBackup(_backups),
            Texts);

    public AuditLogViewModel CreateAuditLog(IFileDialogs dialogs) =>
        new(Session, new ReadAuditLog(_log), new ExportAuditLog(_log, new CsvAuditExporter()), _data, dialogs, Texts);

    public SettingsViewModel CreateSettings(IFileDialogs dialogs, IAppearance appearance) =>
        new(
            Session,
            new SettingsActions(
                new SaveSettings(_settings), new ChangeDataFolder(_data, _settings), _data, dialogs, appearance),
            Texts);

    public AboutViewModel CreateAbout()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var version = assembly.GetName().Version!.ToString(fieldCount: VersionParts);
        return new AboutViewModel(CreateNoticeList(), Texts, version);
    }

    public TermsViewModel CreateTerms() =>
        new(Session, new SaveSettings(_settings), CreateNoticeList(), Texts);

    private const int VersionParts = 3;

    private static ListThirdPartyNotices CreateNoticeList()
    {
        var assembly = Assembly.GetExecutingAssembly();
        return new(new NoticeCatalog(() => assembly.GetManifestResourceStream(NoticesResource)));
    }

    private AnalyzeCredentials CreateAnalysis() =>
        new(_store, Platform.Resolver, Platform.Programs, new KnownTargetsCatalog(), _log, Clock);

    private ListBackups CreateBackupList() => new(_backups, _store, _log);
}
