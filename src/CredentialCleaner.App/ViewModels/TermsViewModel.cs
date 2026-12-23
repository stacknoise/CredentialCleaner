using CommunityToolkit.Mvvm.ComponentModel;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Zustimmung zu den Bedingungen der Microsoft-Bestandteile beim ersten Start.</summary>
public sealed partial class TermsViewModel(Session session, SaveSettings save, ListThirdPartyNotices list, ITexts texts)
    : ObservableObject
{
    private const string MicrosoftLicense = "Microsoft-";
    private const string Separator = "\n\n";

    // Die Bildlaufposition ist wegen der Skalierung nicht immer ganzzahlig.
    private const double EndTolerance = 1;

    private bool _shown;

    /// <summary>Ohne lesbare Einstellungen wird bei jedem Start gefragt.</summary>
    public bool IsRequired => session.Settings.Match(value => !value.TermsAccepted, _ => true);

    /// <summary>Die Lizenztexte von Microsoft im Wortlaut, jeder nur einmal.</summary>
    public string LicenseTexts { get; private set; } = string.Empty;

    /// <summary>Zustimmen geht nur, wenn die Texte angezeigt werden und das Ende zu sehen war.</summary>
    [ObservableProperty]
    public partial bool CanAccept { get; private set; }

    public async Task LoadAsync()
    {
        var result = await list.ExecuteAsync(CancellationToken.None);
        _shown = result.IsSuccess;
        LicenseTexts = result.Match(
            notices => string.Join(Separator, notices
                .Where(notice => notice.License.StartsWith(MicrosoftLicense, StringComparison.Ordinal))
                .Select(notice => notice.LicenseText)
                .Distinct(StringComparer.Ordinal)),
            new EntryTexts(texts).ErrorText);
    }

    /// <summary>
    /// Meldet den sichtbaren Ausschnitt der Texte. Passt alles hinein, ist das Ende sofort erreicht.
    /// Einmal erreicht bleibt erreicht.
    /// </summary>
    public void ReportScroll(double position, double viewport, double extent)
    {
        var laidOut = viewport > default(double) && extent > default(double);
        if (_shown && laidOut && position + viewport >= extent - EndTolerance)
        {
            CanAccept = true;
        }
    }

    /// <summary>Lässt sich die Zustimmung nicht speichern, gilt sie nur für diesen Start.</summary>
    public async Task AcceptAsync()
    {
        await session.Settings.Match(
            async value =>
            {
                var saved = await save.ExecuteAsync(value with { TermsAccepted = true }, CancellationToken.None);
                saved.Match(
                    settings =>
                    {
                        session.Use(settings);
                        return true;
                    },
                    _ => false);
            },
            _ => Task.CompletedTask);
    }
}
