using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using ExtensionConfigUi.Host;
using ExtensionConfigUi.Sandbox.Screenshots;
using Wpf.Ui.Appearance;
using Wpf.Ui.Markup;

namespace ExtensionConfigUi.Sandbox;

/// <summary>
/// A small program that opens the config window without Streamer.bot, for fast changes and for the screenshots of the wiki.
/// It is the only place with a real WPF application. In Streamer.bot there is none, so a change also needs the manual test
/// in Streamer.bot before a release (see CONTRIBUTING.md).
/// </summary>
internal static class Program
{
    /// <summary>
    /// Without arguments it opens the window with the samples. With <c>--screenshots &lt;folder&gt;</c> it saves the screenshots of
    /// the wiki in the folder and stops. <c>--culture &lt;name&gt;</c> and <c>--theme dark|light</c> set the language and the theme
    /// of the windows, also of the screenshots (see <see cref="SandboxOptions"/>).
    /// </summary>
    [STAThread]
    private static int Main(string[] args)
    {
        var options = SandboxOptions.Parse(args, out string? error);
        if (options is null)
        {
            Console.Error.WriteLine(error);
            return 1;
        }

        return options.ScreenshotFolder is { } folder
            ? TakeScreenshots(folder, options.Culture ?? ScreenshotRunner.English, options.Dark)
            : ShowSamples(options);
    }

    private static int ShowSamples(SandboxOptions options)
    {
        if (options.Culture is { } culture)
        {
            UseCulture(culture);
        }

        // The start window follows the same rule as the windows of the library: without --theme, the theme of Windows.
        bool dark = options.Dark ?? HostSettings.UseDarkMode(null);
        var application = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
        application.Resources.MergedDictionaries.Add(
            new ThemesDictionary { Theme = dark ? ApplicationTheme.Dark : ApplicationTheme.Light }
        );
        application.Resources.MergedDictionaries.Add(new ControlsDictionary());
        application.Run(new SandboxWindow(options.Dark));
        return 0;
    }

    private static void UseCulture(CultureInfo culture)
    {
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
    }

    // Without --culture the screenshots are in English on every system, so the texts in the wiki match the texts of the pages. The
    // application has no resources of Wpf.Ui, like Streamer.bot: the window brings its own.
    private static int TakeScreenshots(string folder, CultureInfo culture, bool? dark)
    {
        UseCulture(culture);

        int exitCode = 0;
        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        application.Startup += async (_, _) =>
        {
            try
            {
                await new ScreenshotRunner(folder, culture, dark).RunAsync(Console.Out);
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine(exception);
                exitCode = 1;
            }
            finally
            {
                application.Shutdown();
            }
        };
        application.Run();
        return exitCode;
    }
}
