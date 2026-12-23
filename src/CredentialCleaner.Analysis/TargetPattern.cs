using System.Text.RegularExpressions;

namespace CredentialCleaner.Analysis;

/// <summary>Muster einer eigenen Ausnahme. Ein Stern steht für beliebige Zeichen.</summary>
public static class TargetPattern
{
    private const string Wildcard = "*";
    private const string AnyText = ".*";
    private const string Start = @"\A";
    private const string End = @"\z";
    private const RegexOptions Options =
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking;

    public static bool Matches(string pattern, string target)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        ArgumentNullException.ThrowIfNull(target);
        var parts = pattern.Split(Wildcard).Select(Regex.Escape);
        return Regex.IsMatch(target, Start + string.Join(AnyText, parts) + End, Options);
    }
}
