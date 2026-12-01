using System.Windows;
using System.Windows.Controls;

namespace ExtensionConfigUi.Ui.Controls.Inputs;

/// <summary>A box for one whole number with its name under it. The value is empty (<c>null</c>) or a number.</summary>
internal sealed partial class NumberPart : UserControl
{
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(long?),
        typeof(NumberPart),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)
    );

    public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(
        nameof(Caption),
        typeof(string),
        typeof(NumberPart),
        new PropertyMetadata(string.Empty)
    );

    public NumberPart()
    {
        InitializeComponent();
    }

    public long? Value
    {
        get => (long?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public string Caption
    {
        get => (string)GetValue(CaptionProperty);
        set => SetValue(CaptionProperty, value);
    }
}
