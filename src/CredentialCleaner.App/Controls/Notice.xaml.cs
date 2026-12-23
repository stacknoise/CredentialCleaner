using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CredentialCleaner.App.Controls;

/// <summary>Leerer Zustand oder Fehler: Überschrift, Erklärung und was jetzt möglich ist.</summary>
public sealed partial class Notice : UserControl
{
    public static readonly DependencyProperty TitleProperty = Register(nameof(Title), typeof(string));
    public static readonly DependencyProperty BodyProperty = Register(nameof(Body), typeof(string));
    public static readonly DependencyProperty ActionsProperty = Register(nameof(Actions), typeof(object));

    public Notice() => InitializeComponent();

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Body
    {
        get => (string)GetValue(BodyProperty);
        set => SetValue(BodyProperty, value);
    }

    public object Actions
    {
        get => GetValue(ActionsProperty);
        set => SetValue(ActionsProperty, value);
    }

    private static DependencyProperty Register(string name, Type type) =>
        DependencyProperty.Register(name, type, typeof(Notice), new PropertyMetadata(null));
}
