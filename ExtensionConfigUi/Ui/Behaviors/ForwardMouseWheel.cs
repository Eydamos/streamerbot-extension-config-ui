using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ExtensionConfigUi.Ui.Behaviors;

/// <summary>
/// A scroll viewer inside another one swallows the mouse wheel, also when it has nothing to scroll, so the form behind it does not move.
/// This passes the wheel on to the scroll viewer around it, unless the inner one can scroll in that direction itself.
/// </summary>
internal static class ForwardMouseWheel
{
    public static readonly DependencyProperty EnabledProperty = DependencyProperty.RegisterAttached(
        "Enabled",
        typeof(bool),
        typeof(ForwardMouseWheel),
        new PropertyMetadata(false, OnEnabledChanged)
    );

    public static bool GetEnabled(DependencyObject element) => (bool)element.GetValue(EnabledProperty);

    public static void SetEnabled(DependencyObject element, bool value) => element.SetValue(EnabledProperty, value);

    private static void OnEnabledChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
    {
        if (element is not UIElement scroller)
        {
            return;
        }

        scroller.PreviewMouseWheel -= OnPreviewMouseWheel;
        if (e.NewValue is true)
        {
            scroller.PreviewMouseWheel += OnPreviewMouseWheel;
        }
    }

    private static void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (e.Handled || sender is not ScrollViewer inner || CanScroll(inner, e.Delta))
        {
            return;
        }

        if (VisualTreeHelper.GetParent(inner) is UIElement parent)
        {
            e.Handled = true;
            parent.RaiseEvent(
                new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
                {
                    RoutedEvent = UIElement.MouseWheelEvent,
                    Source = inner,
                }
            );
        }
    }

    // True if the scroll viewer has room to scroll in the direction of the wheel (up for a positive delta).
    private static bool CanScroll(ScrollViewer scroller, int delta) =>
        delta > 0 ? scroller.VerticalOffset > 0 : scroller.VerticalOffset < scroller.ScrollableHeight;
}
