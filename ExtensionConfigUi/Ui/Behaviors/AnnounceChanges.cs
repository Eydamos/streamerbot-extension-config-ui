using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Data;

namespace ExtensionConfigUi.Ui.Behaviors;

/// <summary>
/// Makes a screen reader read a text when it changes, for example the error of a field. WPF reads a live region only when the
/// element tells that it changed, so this attached property does that. The element needs
/// <see cref="AutomationProperties.LiveSettingProperty"/>, and its binding needs <c>NotifyOnTargetUpdated=True</c>.
/// </summary>
internal static class AnnounceChanges
{
    public static readonly DependencyProperty EnabledProperty = DependencyProperty.RegisterAttached(
        "Enabled",
        typeof(bool),
        typeof(AnnounceChanges),
        new PropertyMetadata(false, OnEnabledChanged)
    );

    public static bool GetEnabled(DependencyObject element) => (bool)element.GetValue(EnabledProperty);

    public static void SetEnabled(DependencyObject element, bool value) => element.SetValue(EnabledProperty, value);

    private static void OnEnabledChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
    {
        if (element is not UIElement target)
        {
            return;
        }

        target.RemoveHandler(Binding.TargetUpdatedEvent, new System.EventHandler<DataTransferEventArgs>(OnUpdated));
        if (e.NewValue is true)
        {
            target.AddHandler(Binding.TargetUpdatedEvent, new System.EventHandler<DataTransferEventArgs>(OnUpdated));
        }
    }

    private static void OnUpdated(object sender, DataTransferEventArgs e)
    {
        if (sender is UIElement target)
        {
            AutomationPeer peer = UIElementAutomationPeer.FromElement(target)
                ?? UIElementAutomationPeer.CreatePeerForElement(target);
            peer?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }
    }
}
