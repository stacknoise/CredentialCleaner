using CredentialCleaner.Application;
using CredentialCleaner.Domain;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Läuft weiter, auch wenn die Seite gewechselt wird.</summary>
public sealed class AnalysisRunner(Session session, AnalyzeCredentials analyze, TimeProvider clock)
{
    private CancellationTokenSource? _running;

    public bool IsRunning => _running is not null;

    public AnalysisProgress Progress { get; private set; } = new(AnalysisStage.Reading, default);

    public ErrorCode? Error { get; private set; }

    public event EventHandler? Changed;

    public Task StartAsync() =>
        session.Settings.Match(
            settings => IsRunning ? Task.CompletedTask : RunAsync(settings),
            error => Task.FromResult(Finish(error)));

    public void Cancel() => _running?.Cancel();

    private async Task RunAsync(CleanerSettings settings)
    {
        using var source = new CancellationTokenSource();
        Begin(source);
        var progress = new Progress<AnalysisProgress>(Report);
        try
        {
            var result = await Task.Run(() => analyze.ExecuteAsync(settings, progress, source.Token), source.Token);
            _running = null;
            result.Match(Show, error => Finish(error));
        }
        catch (OperationCanceledException)
        {
            // Abgebrochen: aufgeräumt wird unten.
        }
        finally
        {
            Release();
        }
    }

    private void Begin(CancellationTokenSource source)
    {
        _running = source;
        Progress = new AnalysisProgress(AnalysisStage.Reading, default);
        Finish(error: null);
    }

    /// <summary>Auch nach einem unerwarteten Fehler gilt die Analyse nicht mehr als laufend.</summary>
    private void Release()
    {
        if (IsRunning)
        {
            _running = null;
            Finish(error: null);
        }
    }

    private bool Show(AnalysisReport report)
    {
        session.Show(report, clock.GetLocalNow());
        return Finish(error: null);
    }

    private bool Finish(ErrorCode? error)
    {
        Error = error;
        Changed?.Invoke(this, EventArgs.Empty);
        return error is null;
    }

    private void Report(AnalysisProgress progress)
    {
        // Meldungen kommen zeitversetzt an und dürfen ein fertiges Ergebnis nicht überholen.
        if (IsRunning)
        {
            Progress = progress;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
