using System.Collections.Immutable;
using CredentialCleaner.App.ViewModels;
using CredentialCleaner.Application;
using CredentialCleaner.Domain;
using CredentialCleaner.Storage;

namespace CredentialCleaner.App.Tests;

public sealed class TermsTests
{
    private const string Component = "Sample Component";
    private const string Version = "1.2.3";
    private const string OtherLicense = "MIT";
    private const string MicrosoftLicense = "Microsoft-Sample";
    private const string MicrosoftText = "Sample terms";

    // Höhen im Textfeld: Ausschnitt, ganzer Text und die Positionen dazu.
    private const double Viewport = 260;
    private const double LongText = 1000;
    private const double ShortText = 120;
    private const double Top = 0;
    private const double AlmostEnd = 700;
    private const double End = LongText - Viewport;
    private const double Rounding = 0.5;
    private const double NotLaidOut = 0;

    [Fact]
    public async Task Accepting_the_terms_is_remembered()
    {
        using var harness = new Harness();
        var terms = harness.Terms(new MicrosoftNotices());
        Assert.True(terms.IsRequired);

        await terms.LoadAsync();
        terms.ReportScroll(End, Viewport, LongText);
        Assert.True(terms.CanAccept);
        await terms.AcceptAsync();

        Assert.False(terms.IsRequired);
        Assert.Equal(MicrosoftText, terms.LicenseTexts);
        Assert.True(new SettingsRepository(harness.Folder).Load().Match(value => value.TermsAccepted, _ => false));
    }

    [Fact]
    public async Task Terms_that_cannot_be_shown_cannot_be_accepted()
    {
        using var harness = new Harness();
        var terms = harness.Terms(new NoNotices());

        await terms.LoadAsync();
        terms.ReportScroll(Top, Viewport, ShortText);

        Assert.False(terms.CanAccept);
        Assert.NotEmpty(terms.LicenseTexts);
    }

    [Theory]
    [InlineData(Top, Viewport, LongText, false)]
    [InlineData(AlmostEnd, Viewport, LongText, false)]
    [InlineData(End - Rounding, Viewport, LongText, true)]
    [InlineData(Top, Viewport, ShortText, true)]
    [InlineData(Top, NotLaidOut, NotLaidOut, false)]
    [InlineData(Top, NotLaidOut, LongText, false)]
    public async Task Terms_can_be_accepted_once_the_end_is_visible(
        double position, double viewport, double extent, bool expected)
    {
        using var harness = new Harness();
        var terms = harness.Terms(new MicrosoftNotices());
        await terms.LoadAsync();

        terms.ReportScroll(position, viewport, extent);

        Assert.Equal(expected, terms.CanAccept);
    }

    [Fact]
    public async Task Scrolling_back_up_keeps_the_terms_acceptable()
    {
        using var harness = new Harness();
        var terms = harness.Terms(new MicrosoftNotices());
        await terms.LoadAsync();

        terms.ReportScroll(End, Viewport, LongText);
        terms.ReportScroll(Top, Viewport, LongText);

        Assert.True(terms.CanAccept);
    }

    private sealed class NoNotices : INoticeCatalog
    {
        public Result<ImmutableArray<ThirdPartyNotice>> Load() =>
            Result.Failure<ImmutableArray<ThirdPartyNotice>>(ErrorCode.StorageFailed);
    }

    /// <summary>Zwei Komponenten mit demselben Text von Microsoft und eine andere.</summary>
    private sealed class MicrosoftNotices : INoticeCatalog
    {
        public Result<ImmutableArray<ThirdPartyNotice>> Load() =>
            Result.Success<ImmutableArray<ThirdPartyNotice>>(
                [Notice(MicrosoftLicense, MicrosoftText), Notice(OtherLicense, OtherLicense), Notice(MicrosoftLicense, MicrosoftText)]);

        private static ThirdPartyNotice Notice(string license, string text) =>
            new(Component, Version, license, Copyright: null, Url: null, text, NoticeText: null);
    }
}
