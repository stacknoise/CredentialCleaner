using CredentialCleaner.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace CredentialCleaner.App.Controls;

/// <summary>Verteilt die Breite nach dem Anteil jeder Spalte, in Kopf und Zeilen gleich.</summary>
public sealed partial class ColumnPanel : Panel
{
    private const double Spacing = 12;

    protected override Size MeasureOverride(Size availableSize)
    {
        var widths = Widths(availableSize.Width);
        for (var index = default(int); index < Children.Count; index++)
        {
            Children[index].Measure(new Size(widths[index], availableSize.Height));
        }

        var height = Children.Select(child => child.DesiredSize.Height).DefaultIfEmpty().Max();
        return new Size(double.IsInfinity(availableSize.Width) ? default : availableSize.Width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var widths = Widths(finalSize.Width);
        double left = default;
        for (var index = default(int); index < Children.Count; index++)
        {
            Children[index].Arrange(new Rect(left, default, widths[index], finalSize.Height));
            left += widths[index] + Spacing;
        }

        return finalSize;
    }

    /// <summary>Was nach den Abständen für die Spalten bleibt.</summary>
    public static double FreeWidth(double width, int columns) => width - (Spacing * Math.Max(default, columns - Gap));

    private double[] Widths(double width)
    {
        var weights = Children.Select(WeightOf).ToArray();
        var free = double.IsInfinity(width) ? default : FreeWidth(width, weights.Length);
        var total = weights.Sum();
        return [.. weights.Select(weight => total > default(double) ? Math.Max(default, free) * weight / total : default)];
    }

    private const int Gap = 1;

    private static double WeightOf(UIElement child) =>
        (child as ContentPresenter)?.Content switch
        {
            TableCell cell => cell.CurrentWeight,
            TableColumn column => column.Weight,
            _ => default,
        };
}
