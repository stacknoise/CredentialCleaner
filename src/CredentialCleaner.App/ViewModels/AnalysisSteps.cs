using CredentialCleaner.Application;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Ein Schritt der laufenden Analyse.</summary>
public sealed record AnalysisStep(string Title, string Detail, string State);

/// <summary>Die Schrittanzeige.</summary>
public static class AnalysisSteps
{
    private const string TitlePrefix = "Step_";
    private const string DetailPrefix = "StepDetail_";
    private const string FoundEntries = "StepDetail_Found";
    private const string Done = "StepState_Done";
    private const string Running = "StepState_Running";
    private const string Open = "StepState_Open";

    public static IList<AnalysisStep> Create(AnalysisProgress progress, ITexts texts)
    {
        ArgumentNullException.ThrowIfNull(progress);
        return [.. Enum.GetValues<AnalysisStage>().Select(stage => Step(stage, progress, texts))];
    }

    private static AnalysisStep Step(AnalysisStage stage, AnalysisProgress progress, ITexts texts)
    {
        var detail = stage is AnalysisStage.Reading && progress.Stage > stage
            ? texts.Format(FoundEntries, progress.EntryCount)
            : texts.Find(DetailPrefix + stage);
        var state = stage < progress.Stage ? Done : stage == progress.Stage ? Running : Open;
        return new AnalysisStep(texts.Find(TitlePrefix + stage), detail, texts.Find(state));
    }
}
