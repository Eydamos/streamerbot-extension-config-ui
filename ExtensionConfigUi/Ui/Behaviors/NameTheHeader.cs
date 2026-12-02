using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;

namespace ExtensionConfigUi.Ui.Behaviors;

/// <summary>
/// Gives the button in the head of an expander the name of the expander, for screen readers. The head of a group shows a title,
/// a help text and a switch, so its button has no text of its own. The button is in the template of Wpf.Ui, so it gets the name
/// when the template is applied.
/// </summary>
internal static class NameTheHeader
{
    public static readonly DependencyProperty EnabledProperty = DependencyProperty.RegisterAttached(
        "Enabled",
        typeof(bool),
        typeof(NameTheHeader),
        new PropertyMetadata(false, OnEnabledChanged)
    );

    public static bool GetEnabled(DependencyObject element) => (bool)element.GetValue(EnabledProperty);

    public static void SetEnabled(DependencyObject element, bool value) => element.SetValue(EnabledProperty, value);

    private static void OnEnabledChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
    {
        if (element is not FrameworkElement expander)
        {
            return;
        }

        expander.Loaded -= OnLoaded;
        if (e.NewValue is true)
        {
            expander.Loaded += OnLoaded;
        }
    }

    private static void OnLoaded(object sender, RoutedEventArgs e)
    {
        var expander = (FrameworkElement)sender;
        ToggleButton? header = ButtonsOf(expander).FirstOrDefault(button => button.TemplatedParent == expander);
        header?.SetBinding(
            AutomationProperties.NameProperty,
            new Binding { Source = expander, Path = new PropertyPath(AutomationProperties.NameProperty) }
        );
    }

    private static System.Collections.Generic.IEnumerable<ToggleButton> ButtonsOf(DependencyObject root)
    {
        for (int index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(root, index);
            if (child is ToggleButton button)
            {
                yield return button;
            }

            foreach (ToggleButton inner in ButtonsOf(child))
            {
                yield return inner;
            }
        }
    }
}
