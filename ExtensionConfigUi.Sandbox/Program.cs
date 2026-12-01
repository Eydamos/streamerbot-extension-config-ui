using System;
using System.Windows;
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
    [STAThread]
    private static void Main()
    {
        var application = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
        application.Resources.MergedDictionaries.Add(new ThemesDictionary { Theme = ApplicationTheme.Dark });
        application.Resources.MergedDictionaries.Add(new ControlsDictionary());
        application.Run(new SandboxWindow());
    }
}
