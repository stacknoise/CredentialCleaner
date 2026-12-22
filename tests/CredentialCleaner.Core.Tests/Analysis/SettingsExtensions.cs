using CredentialCleaner.Domain;

namespace CredentialCleaner.Core.Tests.Analysis;

internal static class SettingsExtensions
{
    public static CleanerSettings Excluding(this CleanerSettings settings, string target) =>
        settings with { ExcludedTargets = settings.ExcludedTargets.Add(target) };
}
