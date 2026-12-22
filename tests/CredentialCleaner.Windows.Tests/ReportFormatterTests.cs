using CredentialCleaner.Domain;
using CredentialCleaner.Inspect;

namespace CredentialCleaner.Windows.Tests;

public sealed class ReportFormatterTests
{
    private const string Target = "sample-target";
    private const string Kept = "kept-target";
    private const string User = "tester";
    private const string PreselectedMark = "[x] ";
    private const string DuplicateOfKept = "Duplicate wie " + Kept;
    private const string ProtectedMark = "geschützt";
    private const string Summary = "vorausgewählt: 1";
    private const int LastEntryFromEnd = 2;
    private const string CountedDuplicate = "Befund Duplicate: Vorausgewählt: 1";

    [Fact]
    public void Findings_selection_and_protection_are_shown()
    {
        var entry = Create(Target);
        var finding = new Finding(entry.Id, RuleId.Duplicate, IsPreselected: true, Create(Kept).Id);
        var report = new AnalysisReport(
        [
            new AssessedEntry(entry, IsProtected: false, [finding]),
            new AssessedEntry(Create(Kept), IsProtected: true, []),
        ]);

        var lines = ReportFormatter.Format(report).ReplaceLineEndings().Split(Environment.NewLine);

        Assert.StartsWith(PreselectedMark, lines[default]);
        Assert.EndsWith(DuplicateOfKept, lines[default]);
        Assert.EndsWith(ProtectedMark, lines[^LastEntryFromEnd]);
        Assert.EndsWith(Summary, lines.Last());
    }

    [Theory]
    [InlineData("git:https://secret-token@files.example.test/a", "git:https://***@files.example.test/a")]
    [InlineData("https://user:secret@files.example.test", "https://***@files.example.test")]
    [InlineData("first\nsecond\u001b[2J", "first?second?[2J")]
    public void Secrets_and_control_characters_are_not_printed(string target, string shown)
    {
        var report = new AnalysisReport([new AssessedEntry(Create(target), IsProtected: false, [])]);

        Assert.Contains(shown, ReportFormatter.Format(report), StringComparison.Ordinal);
    }

    [Fact]
    public void Summary_counts_without_naming_entries()
    {
        var entry = Create(Target);
        var finding = new Finding(entry.Id, RuleId.Duplicate, IsPreselected: true, Create(Kept).Id);
        var report = new AnalysisReport([new AssessedEntry(entry, IsProtected: false, [finding])]);

        var summary = ReportSummary.Format(report);

        Assert.Contains(CountedDuplicate, summary, StringComparison.Ordinal);
        Assert.DoesNotContain(Target, summary, StringComparison.Ordinal);
        Assert.DoesNotContain(Kept, summary, StringComparison.Ordinal);
        Assert.DoesNotContain(User, summary, StringComparison.Ordinal);
    }

    private static CredentialEntry Create(string target) =>
        CredentialEntry
            .Create(new CredentialId(CredentialType.Generic, target, User), lastWritten: null)
            .Match(entry => entry, error => throw new InvalidOperationException(error.ToString()));
}
