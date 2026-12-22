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

    private static CredentialEntry Create(string target) =>
        CredentialEntry
            .Create(new CredentialId(CredentialType.Generic, target, User), lastWritten: null)
            .Match(entry => entry, error => throw new InvalidOperationException(error.ToString()));
}
