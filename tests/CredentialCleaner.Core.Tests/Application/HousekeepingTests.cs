using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.Application.Scenario;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Application;

public sealed class HousekeepingTests
{
    private const string Target = "files.example.test";
    private const int DaysKept = CleanerSettings.DefaultRetentionDays;
    private const int OneDayMore = DaysKept + 1;
    private const int One = 1;

    private readonly InMemoryBackups _backups = new();
    private readonly InMemoryAuditLog _log = new();

    private Backup Save(int ageInDays)
    {
        var backup = new Backup(Guid.NewGuid(), Now.AddDays(-ageInDays), []);
        Value(_backups.Save(backup));
        Value(_log.Append(new AuditEntry(backup.Created, AuditAction.Deleted, Entry(Target).Id, [], Error: null)));
        return backup;
    }

    [Theory]
    [InlineData(DaysKept, One)]
    [InlineData(default(int), default(int))]
    public async Task Expired_backups_and_lines_are_removed(int retentionDays, int expected)
    {
        Save(DaysKept);
        Save(OneDayMore);
        var purge = new PurgeExpired(_backups, _log, new FixedClock());

        var report = Value(await purge.ExecuteAsync(
            new CleanerSettings { RetentionDays = retentionDays }, CancellationToken.None));

        Assert.Equal(new PurgeReport(expected, expected), report);
    }

    [Fact]
    public async Task Backups_and_log_are_listed_newest_first_and_deleted()
    {
        var older = Save(DaysKept);
        var newer = Save(default);

        var list = new ListBackups(_backups, new InMemoryCredentialStore(), _log);
        var backups = Value(await list.ExecuteAsync(new CleanerSettings(), CancellationToken.None));
        var lines = Value(await new ReadAuditLog(_log).ExecuteAsync(CancellationToken.None));
        Value(await new DeleteBackup(_backups).ExecuteAsync(older.Id, CancellationToken.None));

        Assert.Equal([newer.Id, older.Id], backups.Select(backup => backup.Id));
        Assert.Equal([newer.Created, older.Created], lines.Select(line => line.Time));
        Assert.Equal(newer.Id, Assert.Single(_backups.Saved.Values).Id);
    }

    [Fact]
    public async Task Settings_export_and_notices_are_passed_through()
    {
        var files = new RecordingFiles();

        Value(await new SaveSettings(files).ExecuteAsync(files.Settings, CancellationToken.None));
        var loaded = Value(await new LoadSettings(files).ExecuteAsync(CancellationToken.None));
        var path = Value(await new ExportAuditLog(_log, files).ExecuteAsync(Target, CancellationToken.None));
        var notices = Value(await new ListThirdPartyNotices(files).ExecuteAsync(CancellationToken.None));

        Assert.Same(files.Settings, loaded);
        Assert.Equal(Target, path);
        Assert.Empty(notices);
    }

    private sealed class RecordingFiles : ISettingsRepository, IAuditExporter, INoticeCatalog
    {
        public CleanerSettings Settings { get; private set; } = new();

        public Result<CleanerSettings> Load() => Result.Success(Settings);

        public Result<CleanerSettings> Save(CleanerSettings settings)
        {
            Settings = settings;
            return Result.Success(settings);
        }

        public Result<string> Export(ImmutableArray<AuditEntry> entries, string path) => Result.Success(path);

        Result<ImmutableArray<ThirdPartyNotice>> INoticeCatalog.Load() =>
            Result.Success(ImmutableArray<ThirdPartyNotice>.Empty);
    }
}
