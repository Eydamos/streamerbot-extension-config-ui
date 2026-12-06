using System;
using System.Windows;
using System.Windows.Interop;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Flow.Show;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Library;

namespace ExtensionConfigUi.Ui.Host;

/// <summary>
/// Shows the windows of <see cref="ShowRunner"/> as dialogs of an owner window, the main window of Streamer.bot. The owner is
/// locked while a window is open. Without an owner, the windows open alone and nothing is locked.
/// </summary>
internal sealed class WindowScreen : IConfigScreen
{
    private readonly bool? _dark;
    private readonly IntPtr _owner;

    /// <param name="dark">The theme of the windows, or <c>null</c> for the theme of Streamer.bot.</param>
    /// <param name="owner">The handle of the owner window, or <see cref="IntPtr.Zero"/> for none.</param>
    public WindowScreen(bool? dark, IntPtr owner)
    {
        _dark = dark;
        _owner = owner;
    }

    /// <summary>
    /// The screen for the windows of Streamer.bot: the main window is the owner. If it is not found, the windows open alone and
    /// <paramref name="warn"/> gets the warning.
    /// </summary>
    public static WindowScreen ForHost(Action<string> warn)
    {
        IntPtr owner = MainWindowFinder.Find();
        if (owner == IntPtr.Zero)
        {
            warn(ShowMessages.MainWindowNotFound);
        }

        return new WindowScreen(dark: null, owner);
    }

    public void Show(ConfigSession session, UiLocalizer localizer)
    {
        var window = new ConfigWindow(_dark);
        window.Open(session, localizer);
        ShowOwned(window);
    }

    public void ShowEnded(ConfigUiResult result, UiLocalizer localizer)
    {
        switch (result)
        {
            case { Status: ConfigUiStatus.LibraryTooOld }:
                ShowOwned(
                    new LibraryTooOldWindow(
                        new LibraryTooOldViewModel(localizer, result.InstalledVersion!, result.RequiredVersion!),
                        _dark
                    )
                );
                break;
            case { Status: ConfigUiStatus.Failed }:
                ShowOwned(new ConfigErrorWindow(new ConfigErrorViewModel(localizer, result.Message!), _dark));
                break;
        }
    }

    private void ShowOwned(Window window)
    {
        if (_owner == IntPtr.Zero)
        {
            window.ShowDialog();
            return;
        }

        new WindowInteropHelper(window).Owner = _owner;
        using var hostLock = new HostWindowLock(_owner);

        // Windows activates the owner when the dialog closes, but only if the owner is enabled by then. The lock does nothing if
        // the using statement disposes it a second time.
        window.Closing += (_, e) =>
        {
            if (!e.Cancel)
            {
                hostLock.Dispose();
            }
        };
        window.ShowDialog();
    }
}
