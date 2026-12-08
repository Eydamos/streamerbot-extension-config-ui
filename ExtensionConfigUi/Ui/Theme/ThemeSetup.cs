using System.Windows;
using System.Windows.Media;
using ExtensionConfigUi.Host;
using Wpf.Ui.Appearance;
using Wpf.Ui.Extensions;
using Wpf.Ui.Markup;

namespace ExtensionConfigUi.Ui.Theme;

/// <summary>
/// Gives a window the look of Wpf.Ui. Streamer.bot gives no resources to the window of an action, so the window brings the
/// dictionaries itself. Call it before the XAML of the window is read, so the controls find their styles.
/// </summary>
internal static class ThemeSetup
{
    /// <summary>
    /// Gives a window the dark or the light look. Without a value, the window uses the look of Streamer.bot. The sandbox gives a
    /// value for the screenshots and the manual test.
    /// </summary>
    public static void Apply(FrameworkElement window, bool? dark)
    {
        bool useDark = dark ?? HostSettings.UseDarkMode(HostFolder.Find());
        window.Resources.MergedDictionaries.Add(
            new ThemesDictionary { Theme = useDark ? ApplicationTheme.Dark : ApplicationTheme.Light }
        );
        window.Resources.MergedDictionaries.Add(new ControlsDictionary());
        ApplyAccent(window.Resources, useDark);
    }

    /// <summary>
    /// Sets the accent colors for the theme. Wpf.Ui does this in the resources of the application, but the window of an action
    /// has no application, so without this the window keeps the accent colors of the light theme. The shades are the ones of
    /// <see cref="ApplicationAccentColorManager"/>: lighter for the dark theme, darker for the light theme.
    /// </summary>
    private static void ApplyAccent(ResourceDictionary resources, bool dark)
    {
        Color system = ApplicationAccentColorManager.GetColorizationColor();
        Color primary = dark ? Shade(system, 15f, -12f) : Shade(system, -5f, 0f);
        Color secondary = dark ? Shade(system, 30f, -24f) : Shade(system, -10f, 0f);
        Color tertiary = dark ? Shade(system, 45f, -36f) : Shade(system, -15f, 0f);

        resources["SystemAccentColor"] = system;
        resources["SystemAccentColorPrimary"] = primary;
        resources["SystemAccentColorSecondary"] = secondary;
        resources["SystemAccentColorTertiary"] = tertiary;
        resources["SystemAccentBrush"] = Brush(secondary);
        resources["SystemFillColorAttentionBrush"] = Brush(secondary);
        resources["AccentTextFillColorPrimaryBrush"] = Brush(tertiary);
        resources["AccentTextFillColorSecondaryBrush"] = Brush(tertiary);
        resources["AccentTextFillColorTertiaryBrush"] = Brush(secondary);
        resources["AccentFillColorSelectedTextBackgroundBrush"] = Brush(system);
        resources["AccentFillColorDefaultBrush"] = Brush(secondary);
        resources["AccentFillColorSecondaryBrush"] = Brush(secondary, 0.9);
        resources["AccentFillColorTertiaryBrush"] = Brush(secondary, 0.8);

        // The primary button. The themes do not hold these keys, Wpf.Ui adds them to the application at run time. Without them
        // the button has no background.
        Color onAccent = dark ? Colors.Black : Colors.White;
        resources["AccentButtonBackground"] = Brush(secondary);
        resources["AccentButtonBackgroundPointerOver"] = Brush(secondary, 0.9);
        resources["AccentButtonBackgroundPressed"] = Brush(secondary, 0.8);
        resources["AccentButtonForeground"] = Brush(onAccent);
        resources["AccentButtonForegroundPointerOver"] = Brush(onAccent);
        resources["AccentButtonForegroundPressed"] = Brush(onAccent, 0.8);
    }

    private static Color Shade(Color color, float brightness, float saturation) =>
        color.UpdateBrightness(brightness).UpdateSaturation(saturation);

    private static SolidColorBrush Brush(Color color, double opacity = 1.0)
    {
        var brush = new SolidColorBrush(color) { Opacity = opacity };
        brush.Freeze();
        return brush;
    }
}
