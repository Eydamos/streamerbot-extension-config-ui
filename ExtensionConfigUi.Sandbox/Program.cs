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
    /// Without arguments it opens the window with the samples. With <c>--screenshots &lt;folder&gt;</c> it saves the screenshots of
    /// the field types in the folder and stops.
    /// </summary>
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length == 2 && args[0] == _screenshotsOption)
        {
            return TakeScreenshots(args[1]);
        }

        var application = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
        application.Resources.MergedDictionaries.Add(new ThemesDictionary { Theme = ApplicationTheme.Dark });
        application.Resources.MergedDictionaries.Add(new ControlsDictionary());
        application.Run(new SandboxWindow());
        return 0;
    }

    // The screenshots are in English on every system, so the texts in the wiki match the texts of the pages. The application has no
    // resources of Wpf.Ui, like Streamer.bot: the window brings its own.
    private static int TakeScreenshots(string folder)
    {
        CultureInfo.DefaultThreadCurrentCulture = ScreenshotRunner.English;
        CultureInfo.DefaultThreadCurrentUICulture = ScreenshotRunner.English;
        Thread.CurrentThread.CurrentCulture = ScreenshotRunner.English;
        Thread.CurrentThread.CurrentUICulture = ScreenshotRunner.English;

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
