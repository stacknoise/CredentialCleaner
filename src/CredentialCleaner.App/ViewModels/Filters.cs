using CommunityToolkit.Mvvm.ComponentModel;

namespace CredentialCleaner.App.ViewModels;

/// <summary>Ein Filterknopf mit Anzahl.</summary>
public sealed partial class FilterOption(int key, string label, Action<int> pick) : ObservableObject
{
    public int Key { get; } = key;

    public string Label { get; } = label;

    [ObservableProperty]
    public partial bool IsActive { get; set; }

    public void Pick() => pick(Key);
}

/// <summary>Knöpfe für die Werte einer Aufzählung.</summary>
public static class Filters
{
    private static readonly System.Text.CompositeFormat CountFormat = System.Text.CompositeFormat.Parse("{0} · {1}");

    public static IList<FilterOption> Create<TKind>(
        TKind active,
        Func<TKind, string> label,
        Func<TKind, int> count,
        Action<TKind> pick)
        where TKind : struct, Enum =>
        [
            .. Enum.GetValues<TKind>().Select(kind => new FilterOption(
                Convert.ToInt32(kind, System.Globalization.CultureInfo.InvariantCulture),
                string.Format(System.Globalization.CultureInfo.CurrentCulture, CountFormat, label(kind), count(kind)),
                key => pick((TKind)Enum.ToObject(typeof(TKind), key)))
            {
                IsActive = EqualityComparer<TKind>.Default.Equals(kind, active),
            }),
        ];
}
