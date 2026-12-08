using System;
using System.Diagnostics;
using ExtensionConfigUi.Ui.Host.Native;

namespace ExtensionConfigUi.Ui.Host;

/// <summary>
/// Finds the main window of Streamer.bot. An action has no access to it, so the finder looks at the windows of the process:
/// the first visible window without an owner whose title starts with "Streamer.bot". The config window has an owner, so
/// the finder does not pick a config window of another action.
/// </summary>
internal static class MainWindowFinder
{
    private const string _titleStart = "Streamer.bot";

    /// <summary>The handle of the main window, or <see cref="IntPtr.Zero"/> if no window fits.</summary>
    public static IntPtr Find()
    {
        uint process;
        using (var current = Process.GetCurrentProcess())
        {
            process = (uint)current.Id;
        }

        IntPtr found = IntPtr.Zero;
        NativeMethods.EnumWindows(
            (window, _) =>
            {
                if (!IsMainWindow(window, process))
                {
                    return true;
                }

                found = window;
                return false;
            },
            IntPtr.Zero
        );
        return found;
    }

    // GetWindowThreadProcessId returns 0 if the window is gone.
    private static bool IsMainWindow(IntPtr window, uint process) =>
        NativeMethods.IsWindowVisible(window)
        && NativeMethods.GetWindow(window, NativeMethods.OwnerWindow) == IntPtr.Zero
        && NativeMethods.GetWindowThreadProcessId(window, out uint owner) != 0
        && owner == process
        && TitleOf(window).StartsWith(_titleStart, StringComparison.Ordinal);

    private static string TitleOf(IntPtr window)
    {
        int length = NativeMethods.GetWindowTextLength(window);
        if (length <= 0)
        {
            return string.Empty;
        }

        char[] title = new char[length + 1];
        int copied = NativeMethods.GetWindowText(window, title, title.Length);
        return new string(title, 0, copied);
    }
}
