using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Wpf.Ui.Controls;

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
        PreviewKeyDown += OnKeyBeforeAShortcut;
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

    // The box takes over its text only when the focus leaves it. The shortcuts of the window (Ctrl+S, Esc) keep the focus, so
    // the box must take over the text before they run, else the old number is saved. The box does that on Enter.
    private static void OnKeyBeforeAShortcut(object sender, KeyEventArgs e)
    {
        if (e.Key is Key.S or Key.Escape && e.OriginalSource is NumberBox box)
        {
            box.RaiseEvent(
                new KeyEventArgs(e.KeyboardDevice, e.InputSource, e.Timestamp, Key.Enter)
                {
                    RoutedEvent = Keyboard.PreviewKeyUpEvent,
                }
            );
        }
    }

    /// <summary>The highest number that the box accepts. The rules of the field set it.</summary>
    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }
}
