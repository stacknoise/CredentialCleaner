using System.Collections.Immutable;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.Application.Scenario;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Application;

public sealed class UiSupportTests
{
    private const string First = "https://first.example.test";
    private const string Second = "https://second.example.test";
    private const string Chosen = "chosen";
    private const int One = 1;

    private readonly CredentialEntry _first = Entry(First);
    private readonly CredentialEntry _second = Entry(Second);

    [Fact]
    public async Task Backed_up_entries_show_what_happened_since()
    {
        var scenario = new Scenario(_first, _second);
        var cleanup = Value(await scenario.CleanAsync(createBackup: true, _first, _second));
        await scenario.RestoreAsync(cleanup.BackupId!.Value, new RestoreItem(_first.Id));
        Value(scenario.Inner.Write(new StoredCredential(_second, new CredentialSecrets())));

        var overview = await ListAsync(scenario, new CleanerSettings());

        Assert.Equal(
            [BackedUpState.Restored, BackedUpState.Present],
            overview.Entries.Select(entry => entry.State));
        Assert.Equal(Now.AddDays(CleanerSettings.DefaultRetentionDays), overview.DeletedAfter);
    }

    [Fact]
    public async Task Removed_entries_and_unlimited_retention()
    {
        var scenario = new Scenario(_first);
        Value(await scenario.CleanAsync(createBackup: true, _first));

        var overview = await ListAsync(scenario, new CleanerSettings { RetentionDays = default });

        Assert.Equal(BackedUpState.Removed, Assert.Single(overview.Entries).State);
        Assert.Null(overview.DeletedAfter);
    }

    [Fact]
    public async Task Analysis_reports_its_steps_and_writes_one_line_without_targets()
    {
        var facts = new FixedFacts();
        var log = new InMemoryAuditLog();
        var steps = new List<AnalysisStage>();
        var analyze = new AnalyzeCredentials(
            new InMemoryCredentialStore(_first), new RecordingHostResolver(), facts, facts, log, new FixedClock());

        Value(await analyze.ExecuteAsync(
            new CleanerSettings(), new Steps(steps), TestContext.Current.CancellationToken));

        Assert.Equal([AnalysisStage.Reading, AnalysisStage.Resolving, AnalysisStage.Assessing], steps);
        var line = Assert.Single(log.Lines);
        Assert.Null(line.Entry);
        Assert.Equal(new AnalysisSummary(Checked: One, default, default, default, AllRules: true), line.Analysis);
    }

    [Theory]
    [InlineData(null, Chosen, Chosen)]
    [InlineData(ErrorCode.FolderNotEmpty, null, null)]
    public async Task Data_folder_is_remembered_only_after_copying(ErrorCode? copy, string? stored, string? moved)
    {
        var folder = new FakeFolder(copy);
        var settings = new FakeSettings();

        var result = await new ChangeDataFolder(folder, settings).ExecuteAsync(Chosen, CancellationToken.None);

        Assert.Equal(copy, result.FindError());
        Assert.Equal((stored, moved), (settings.Current.DataFolder, folder.Moved));
    }

    private static async Task<BackupOverview> ListAsync(Scenario scenario, CleanerSettings settings)
    {
        var list = new ListBackups(scenario.Backups, scenario.Store, scenario.Log);
        return Assert.Single(Value(await list.ExecuteAsync(settings, CancellationToken.None)));
    }

    private sealed class Steps(List<AnalysisStage> seen) : IProgress<AnalysisProgress>
    {
        public void Report(AnalysisProgress value) => seen.Add(value.Stage);
    }

    private sealed class FakeFolder(ErrorCode? error) : IDataFolder
    {
        public string Location => string.Empty;

        public string? Moved { get; private set; }

        public Result<string> CopyTo(string? folder) =>
            error is { } failed ? Result.Failure<string>(failed) : Result.Success(Location);

        public Result<string> MoveTo(string? folder)
        {
            Moved = folder;
            return Result.Success(Location);
        }
    }

    private sealed class FakeSettings : ISettingsRepository
    {
        public CleanerSettings Current { get; private set; } = new();

        public Result<CleanerSettings> Load() => Result.Success(Current);

        public Result<CleanerSettings> Save(CleanerSettings settings)
        {
            Current = settings;
            return Result.Success(settings);
        }
    }
}
