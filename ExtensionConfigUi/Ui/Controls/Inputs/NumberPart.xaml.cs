using System.Windows;
using System.Windows.Controls;

namespace ExtensionConfigUi.Ui.Controls.Inputs;

/// <summary>A box for one whole number with arrows and its name under it. The value is empty (<c>null</c>) or a number.</summary>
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

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum),
        typeof(double),
        typeof(NumberPart),
        new PropertyMetadata(double.MaxValue)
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

    /// <summary>The highest number that the box accepts. The rules of the field set it.</summary>
    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }
}
