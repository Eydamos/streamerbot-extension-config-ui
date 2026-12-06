using System.Windows;
using System.Windows.Automation;
using System.Windows.Data;

namespace ExtensionConfigUi.Ui.Behaviors;

/// <summary>
/// Gives an input the name and the help text of its field, for screen readers. The data context of the input is the view model
/// of the field: its label is the name, its help text is the help text. Each input that the keyboard reaches has the property.
/// </summary>
internal static class FieldAutomation
{
    public static readonly DependencyProperty EnabledProperty = AttachedEnabled.Register(
        typeof(FieldAutomation),
        OnEnabledChanged
    );

    public static bool GetEnabled(DependencyObject element) => (bool)element.GetValue(EnabledProperty);

    public static void SetEnabled(DependencyObject element, bool value) => element.SetValue(EnabledProperty, value);

    private static void OnEnabledChanged(DependencyObject element, bool enabled)
    {
        if (element is FrameworkElement input && enabled)
        {
            input.SetBinding(AutomationProperties.NameProperty, new Binding("Label"));
            input.SetBinding(AutomationProperties.HelpTextProperty, new Binding("Help"));
        }
    }
}
