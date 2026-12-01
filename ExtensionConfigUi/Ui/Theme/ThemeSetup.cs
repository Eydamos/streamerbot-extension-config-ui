using System.Windows;
using ExtensionConfigUi.Host;
using Wpf.Ui.Appearance;
using Wpf.Ui.Markup;

namespace ExtensionConfigUi.Ui.Theme;

/// <summary>
/// Gives a window the look of Wpf.Ui. Streamer.bot gives no resources to the window of an action, so the window brings the
/// dictionaries itself. Call it before the XAML of the window is read, so the controls find their styles.
/// </summary>
internal static class ThemeSetup
{
    public static void Apply(FrameworkElement window)
    {
        bool dark = HostSettings.UseDarkMode(HostFolder.Find());
        window.Resources.MergedDictionaries.Add(
            new ThemesDictionary { Theme = dark ? ApplicationTheme.Dark : ApplicationTheme.Light }
        );
        window.Resources.MergedDictionaries.Add(new ControlsDictionary());
    }
}
