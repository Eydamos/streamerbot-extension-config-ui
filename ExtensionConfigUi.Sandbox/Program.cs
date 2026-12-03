using System;
using System.Globalization;
using System.Threading;
using System.Windows;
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
    private const string _screenshotsOption = "--screenshots";

    /// <summary>
    /// Without arguments it opens the window with the samples. <c>--culture &lt;name&gt;</c> and <c>--theme dark|light</c> set the
    /// language and the theme of the windows (see <see cref="SandboxOptions"/>). With <c>--screenshots &lt;folder&gt;</c> it saves
    /// the screenshots of the field types in the folder and stops.
    /// </summary>
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length == 2 && args[0] == _screenshotsOption)
        {
            return TakeScreenshots(args[1]);
        }

        var options = SandboxOptions.Parse(args, out string? error);
        if (options is null)
        {
            Console.Error.WriteLine(error);
            return 1;
        }

        if (options.Culture is { } culture)
        {
            UseCulture(culture);
        }

        var application = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
        application.Resources.MergedDictionaries.Add(
            new ThemesDictionary { Theme = options.Dark == false ? ApplicationTheme.Light : ApplicationTheme.Dark }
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

    // The screenshots are in English on every system, so the texts in the wiki match the texts of the pages. The application has no
    // resources of Wpf.Ui, like Streamer.bot: the window brings its own.
    private static int TakeScreenshots(string folder)
    {
        UseCulture(ScreenshotRunner.English);

        int exitCode = 0;
        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        application.Startup += async (_, _) =>
        {
            try
            {
                await new ScreenshotRunner(folder).RunAsync(Console.Out);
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
