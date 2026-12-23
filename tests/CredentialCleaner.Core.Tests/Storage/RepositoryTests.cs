using System.Text;
using CredentialCleaner.Domain;
using CredentialCleaner.Storage;
using static CredentialCleaner.Core.Tests.Application.Scenario;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Storage;

public sealed class RepositoryTests : IDisposable
{
    private const string Target = "files.example.test";
    private const string Excluded = "Keep.Example.Test";
    private const string Formula = "=cmd";
    private const string Broken = "not json";
    private const string EmptyObject = "{}";
    private const string BackupPrefix = "backup-";
    private const string BackupExtension = ".json";
    private const string Defused = "\"'" + Formula + "\"";

    private static readonly byte[] Payload = [1, 2];
    private const string BrokenName = "backup-broken.json";
    private const string BackupFolder = "backups";
    private const string AuditFile = "audit-log.json";
    private const string ExportFile = "export.csv";
    private const string AnalysisWords = "Einträge geprüft: 0";
    private const string BackupWords = "Einträge gesichert: 0";
    private const string Notices = "[{\"name\":\"Sample\",\"version\":\"1.0\",\"license\":\"MIT\",\"licenseText\":\"text\"}]";

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory();

    public void Dispose() => _folder.Delete(recursive: true);

    private static AuditEntry Line(string target, DateTimeOffset time) =>
        new(time, AuditAction.Deleted, Entry(target).Id, [RuleId.Orphaned], ErrorCode.NotFound);

    [Fact]
    public void Backups_are_saved_listed_and_deleted()
    {
        var repository = new BackupRepository(_folder.FullName);
        var backup = new Backup(Guid.NewGuid(), Now, [new BackupEntry(Entry(Target).Id, Old, Payload)]);
        Assert.Empty(Value(repository.List()));

        Value(repository.Save(backup));
        var loaded = Value(repository.Load(backup.Id));
        File.WriteAllText(Path.Combine(_folder.FullName, BackupFolder, BrokenName), Broken);

        var saved = Assert.Single(backup.Entries);
        Assert.Equal(saved.Payload, Assert.Single(loaded.Entries).Payload);
        Assert.Equal(saved.Id, Assert.Single(loaded.Entries).Id);
        Assert.Equal(backup.Id, Assert.Single(Value(repository.List())).Id);
        Value(repository.Delete(backup.Id));
        Assert.Equal(ErrorCode.NotFound, repository.Load(backup.Id).FindError());
        Assert.Equal(ErrorCode.NotFound, repository.Delete(backup.Id).FindError());
    }

    [Fact]
    public void Backup_without_entries_counts_as_damaged()
    {
        var repository = new BackupRepository(_folder.FullName);
        var id = Guid.NewGuid();
        var folder = _folder.CreateSubdirectory(BackupFolder);
        File.WriteAllText(Path.Combine(folder.FullName, BackupPrefix + id + BackupExtension), EmptyObject);

        Assert.Equal(ErrorCode.StorageFailed, repository.Load(id).FindError());
        Assert.Empty(Value(repository.List()));
    }

    [Fact]
    public void Audit_log_appends_and_forgets_old_lines()
    {
        var log = new AuditLog(_folder.FullName);

        Value(log.Append(Line(Target, Old)));
        Value(log.Append(Line(Target, Now)));
        var removed = Value(log.RemoveOlderThan(Recent));

        Assert.NotEqual(default, removed);
        Assert.Equal(Now, Assert.Single(Value(log.Read())).Time);
    }

    [Fact]
    public void Damaged_log_is_reported_and_not_overwritten()
    {
        var path = Path.Combine(_folder.FullName, AuditFile);
        File.WriteAllText(path, Broken);
        var log = new AuditLog(_folder.FullName);

        Assert.Equal(ErrorCode.StorageFailed, log.Read().FindError());
        Assert.Equal(ErrorCode.StorageFailed, log.Append(Line(Target, Now)).FindError());
        Assert.Equal(Broken, File.ReadAllText(path));
    }

    [Fact]
    public void Settings_keep_their_values_and_ignore_case()
    {
        var repository = new SettingsRepository(_folder.FullName);
        Assert.Equal(CleanerSettings.DefaultRetentionDays, Value(repository.Load()).RetentionDays);
        var settings = new CleanerSettings
        {
            Theme = ThemeChoice.Sand,
            ExcludedTargets = [Excluded],
            DisabledRules = [RuleId.Unreachable],
        };

        Value(repository.Save(settings));
        var loaded = Value(repository.Load());

        Assert.Equal(ThemeChoice.Sand, loaded.Theme);
        Assert.Contains(Excluded.ToUpperInvariant(), loaded.ExcludedTargets);
        Assert.Contains(RuleId.Unreachable, loaded.DisabledRules);
    }

    [Fact]
    public void Written_dates_keep_the_latest_per_entry()
    {
        var dates = new WrittenDates(_folder.FullName);
        var id = Entry(Target).Id;

        Value(dates.Record(new(id, Recent, Old)));
        Value(dates.Record(new(id, Now, Old)));

        Assert.Equal(Now, Assert.Single(Value(dates.Read())).Written);
    }

    [Fact]
    public void Export_quotes_fields_and_defuses_formulas()
    {
        var path = Path.Combine(_folder.FullName, ExportFile);
        var exporter = new CsvAuditExporter();

        Value(exporter.Export([Line(Formula, Now)], path));

        var text = File.ReadAllText(path);
        Assert.Contains(Defused, text, StringComparison.Ordinal);
        Assert.Equal(ErrorCode.StorageFailed, FailedExport(exporter).FindError());
    }

    [Fact]
    public void Export_describes_analyses_and_backups_in_words()
    {
        var path = Path.Combine(_folder.FullName, ExportFile);
        var run = new AnalysisSummary(default, default, default, default, AllRules: true);
        var saved = new BackupSummary(default, default, BackupReason.Cleanup);

        Value(new CsvAuditExporter().Export(
            [
                new(Now, AuditAction.Analyzed, Entry: null, [], Error: null, Analysis: run),
                new(Now, AuditAction.BackedUp, Entry: null, [], Error: null, Backup: saved),
            ],
            path));

        var text = File.ReadAllText(path);
        Assert.Contains(AnalysisWords, text, StringComparison.Ordinal);
        Assert.Contains(BackupWords, text, StringComparison.Ordinal);
    }

    private Result<string> FailedExport(CsvAuditExporter exporter) =>
        exporter.Export([], Path.Combine(_folder.FullName, Target, ExportFile));

    [Fact]
    public void Notices_are_read_from_the_resource()
    {
        var catalog = new NoticeCatalog(() => new MemoryStream(Encoding.UTF8.GetBytes(Notices)));

        Assert.Single(Value(catalog.Load()));
        Assert.Equal(ErrorCode.StorageFailed, new NoticeCatalog(() => null).Load().FindError());
    }
}
