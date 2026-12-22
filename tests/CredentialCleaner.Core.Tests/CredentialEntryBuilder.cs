using System.Collections.Immutable;
using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;

namespace CredentialCleaner.Core.Tests;

/// <summary>Erfundene Einträge und Fakten für die Tests.</summary>
internal static class CredentialEntryBuilder
{
    public const string User = "tester";
    public const string OtherUser = "guest";
    public const string Url = "https://files.example.test";
    public const string UnrelatedProgram = "Other Tool";

    public static readonly DateTimeOffset Now = new(2030, 6, 15, 12, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset Recent = Now.AddDays(-1);
    public static readonly DateTimeOffset Old = Now.AddYears(-3);

    public static readonly KnownTargets Known = new(
        ["vendor/", "system/"],
        [new KnownProgram("Sample Suite", "Sample")]);

    public static CredentialEntry Entry(
        string target,
        CredentialType type = CredentialType.Generic,
        string userName = User,
        DateTimeOffset? lastWritten = null) =>
        CredentialEntry
            .Create(new CredentialId(type, target, userName), lastWritten)
            .Match(entry => entry, error => throw new InvalidOperationException(error.ToString()));

    public static AnalysisContext Context(params CredentialEntry[] entries) =>
        new([.. entries], new CleanerSettings(), Known, Now, [], [UnrelatedProgram]);
}
