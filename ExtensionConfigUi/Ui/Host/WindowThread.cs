using System;
using System.Threading;
using System.Windows.Threading;

namespace ExtensionConfigUi.Ui.Host;

/// <summary>
/// Runs the windows of the library on a thread of their own. The action has no WPF thread, so each call gets a new STA thread
/// with a dispatcher, and the action waits until the windows are closed.
/// </summary>
/// <remarks>
/// The work must not throw: an exception on this thread would end Streamer.bot. <c>ShowRunner</c> catches every error.
/// </remarks>
internal static class WindowThread
{
    /// <returns>The result of the work, or <c>null</c> if the thread ended without one, for example after an abort.</returns>
    public static T? Run<T>(Func<T> work)
        where T : class
    {
        T? result = null;
        var thread = new Thread(() =>
        {
            // The dialogs wait for their answer on the context of the dispatcher.
            Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(dispatcher));
            try
            {
                result = work();
            }
            finally
            {
                dispatcher.InvokeShutdown();
            }
        })
        {
            // The thread must not keep Streamer.bot alive when it ends.
            IsBackground = true,
            Name = "ExtensionConfigUi",
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        return result;
    }
}
