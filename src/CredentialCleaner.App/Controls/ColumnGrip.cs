using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.System;

namespace CredentialCleaner.App.Controls;

/// <summary>Griff am rechten Rand eines Spaltenkopfs: mit der Maus ziehen oder mit den Pfeiltasten schieben.</summary>
public sealed partial class ColumnGrip : UserControl
{
    private const double KeyStep = 16;
    private const double LineWidth = 2;
    private const string LineBrush = "InputBorderBrush";
    private const string SurfaceBrush = "SubtleSurfaceBrush";

    private double _last;

    public ColumnGrip()
    {
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.SizeWestEast);
        IsTabStop = true;
        UseSystemFocusVisuals = true;
        var line = new Rectangle { Width = LineWidth, Fill = Brush(LineBrush) };
        Content = new Grid { Background = Brush(SurfaceBrush), Children = { line } };
    }

    /// <summary>
    /// Nimmt die gewünschte Verschiebung in Pixeln, nach rechts positiv, und gibt die ausgeführte zurück.
    /// </summary>
    public Func<double, double>? Move { get; set; }

    protected override AutomationPeer OnCreateAutomationPeer() => new ColumnGripAutomationPeer(this);

    protected override void OnPointerPressed(PointerRoutedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        e.Handled = CapturePointer(e.Pointer);
        _last = Position(e);
    }

    protected override void OnPointerMoved(PointerRoutedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (PointerCaptures is { Count: > default(int) } && Move is { } move)
        {
            // Am Anschlag bleibt der Bezug stehen, sonst läuft der Griff dem Zeiger davon.
            _last += move(Position(e) - _last);
        }
    }

    protected override void OnPointerReleased(PointerRoutedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        ReleasePointerCapture(e.Pointer);
    }

    protected override void OnKeyDown(KeyRoutedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (e.Key is VirtualKey.Left or VirtualKey.Right)
        {
            Move?.Invoke(e.Key is VirtualKey.Left ? -KeyStep : KeyStep);
            e.Handled = true;
        }
    }

    private static Brush Brush(string key) => (Brush)Microsoft.UI.Xaml.Application.Current.Resources[key];

    private static double Position(PointerRoutedEventArgs e) => e.GetCurrentPoint(null).Position.X;

    private sealed partial class ColumnGripAutomationPeer(ColumnGrip owner) : FrameworkElementAutomationPeer(owner)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Thumb;
    }
}
