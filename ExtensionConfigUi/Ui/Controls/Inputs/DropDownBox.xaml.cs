using System.Windows;
using System.Windows.Controls;

namespace ExtensionConfigUi.Ui.Controls.Inputs;

/// <summary>A closed field with a text that opens a pop-up. The pop-up holds <see cref="DropContent"/>.</summary>
internal sealed partial class DropDownBox : UserControl
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(DropDownBox),
        new PropertyMetadata(string.Empty)
    );

    public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
        nameof(IsOpen),
        typeof(bool),
        typeof(DropDownBox),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)
    );

    public static readonly DependencyProperty DropContentProperty = DependencyProperty.Register(
        nameof(DropContent),
        typeof(object),
        typeof(DropDownBox),
        new PropertyMetadata(null)
    );

    public DropDownBox()
    {
        InitializeComponent();
    }

    /// <summary>The text of the closed field.</summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>What the pop-up shows.</summary>
    public object? DropContent
    {
        get => GetValue(DropContentProperty);
        set => SetValue(DropContentProperty, value);
    }
}
