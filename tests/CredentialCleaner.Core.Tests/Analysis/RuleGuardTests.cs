using CredentialCleaner.Analysis;
using CredentialCleaner.Domain;
using static CredentialCleaner.Core.Tests.CredentialEntryBuilder;

namespace CredentialCleaner.Core.Tests.Analysis;

public sealed class RuleGuardTests
{
    [Fact]
    public void Rules_reject_a_missing_context()
    {
        ICleanupRule[] rules = [new OutdatedRule(), new UnreachableRule(), new DuplicateRule(), new OrphanedRule()];

        Assert.All(rules, rule => Assert.Throws<ArgumentNullException>(() => rule.Evaluate(null!)));
        Assert.Throws<ArgumentNullException>(() => RuleEngine.CreateDefault().Evaluate(null!));
        Assert.Throws<ArgumentNullException>(() => TargetParser.FindServer(null!));
    }

    [Fact]
    public void Protection_requires_all_arguments()
    {
        var entry = Entry(Url);
        var settings = new CleanerSettings();

        Assert.Throws<ArgumentNullException>(() => ProtectionPolicy.IsProtected(null!, settings, Known));
        Assert.Throws<ArgumentNullException>(() => ProtectionPolicy.IsProtected(entry, null!, Known));
        Assert.Throws<ArgumentNullException>(() => ProtectionPolicy.IsProtected(entry, settings, null!));
    }
}
