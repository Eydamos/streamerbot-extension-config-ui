using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Ui.Behaviors;

/// <summary>
/// Gives the arrow of a combo box the size and the colour of the arrow of the DropDownBox, so a choice and a multiple choice look
/// the same. The template of Wpf.Ui sets the arrow to 11 and to a lighter colour. A style cannot change a value that a template
/// sets, so the behavior sets the values on the arrow itself when the combo box is loaded.
/// </summary>
internal static class DropDownBoxArrow
{
    // The size of the symbol in DropDownBox.xaml.
    private const double _arrowSize = 16;

    // The name of the arrow in the template of the combo box of Wpf.Ui.
    private const string _arrowName = "ChevronIcon";

    public static readonly DependencyProperty EnabledProperty = DependencyProperty.RegisterAttached(
        "Enabled",
        typeof(bool),
        typeof(DropDownBoxArrow),
        new PropertyMetadata(false, OnEnabledChanged)
    );

    public static bool GetEnabled(DependencyObject element) => (bool)element.GetValue(EnabledProperty);

    public static void SetEnabled(DependencyObject element, bool value) => element.SetValue(EnabledProperty, value);

    private static void OnEnabledChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
    {
        if (element is not ComboBox box)
        {
            return;
        }

        box.Loaded -= OnLoaded;
        if (e.NewValue is true)
        {
            box.Loaded += OnLoaded;
        }
    }

    private static void OnLoaded(object sender, RoutedEventArgs e)
    {
        var box = (ComboBox)sender;
        box.ApplyTemplate();
        if (box.Template?.FindName(_arrowName, box) is not SymbolIcon arrow)
        {
            return;
        }

        arrow.FontSize = _arrowSize;
        arrow.SetBinding(IconElement.ForegroundProperty, new Binding(nameof(box.Foreground)) { Source = box });
    }
}
