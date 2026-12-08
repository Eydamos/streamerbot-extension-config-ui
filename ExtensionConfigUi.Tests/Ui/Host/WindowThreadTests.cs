using System;
using System.Threading;
using System.Windows.Threading;
using ExtensionConfigUi.Ui.Host;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Ui.Host;

[TestFixture]
public class WindowThreadTests
{
    [Test]
    public void Run_RunsOnAnStaThreadWithADispatcherContext()
    {
        int caller = Environment.CurrentManagedThreadId;

        string? result = WindowThread.Run(() =>
            Thread.CurrentThread.GetApartmentState()
            + " "
            + (SynchronizationContext.Current is DispatcherSynchronizationContext)
            + " "
            + (Environment.CurrentManagedThreadId != caller)
            + " "
            + Thread.CurrentThread.IsBackground
        );

        Assert.That(result, Is.EqualTo("STA True True True"));
    }

    [Test]
    public void Run_WorkWithoutResult_ReturnsNull()
    {
        Assert.That(WindowThread.Run<string>(() => null!), Is.Null);
    }
}
