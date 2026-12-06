using System;
using System.Threading;
using ExtensionConfigUi.Ui.Host.Native;

namespace ExtensionConfigUi.Ui.Host;

/// <summary>
/// Locks the main window of Streamer.bot while a window of the library is open. The main window belongs to another thread,
/// so a dialog does not lock it on its own. If the lock were never released, Streamer.bot would stay locked. So the lock
/// is also released when the domain of the action unloads.
/// </summary>
internal sealed class HostWindowLock : IDisposable
{
    private IntPtr _window;

    public HostWindowLock(IntPtr window)
    {
        // The call returns true if the window was disabled before, for example by a dialog of Streamer.bot. That dialog
        // enables the window again, so the lock must not do it.
        if (NativeMethods.EnableWindow(window, false))
        {
            return;
        }

        _window = window;
        AppDomain.CurrentDomain.DomainUnload += OnUnload;
    }

    /// <summary>Releases the main window, if the lock disabled it. A second call does nothing.</summary>
    public void Dispose()
    {
        IntPtr window = Interlocked.Exchange(ref _window, IntPtr.Zero);
        if (window == IntPtr.Zero)
        {
            return;
        }

        NativeMethods.EnableWindow(window, true);
        AppDomain.CurrentDomain.DomainUnload -= OnUnload;
    }

    private void OnUnload(object? sender, EventArgs e) => Dispose();
}
