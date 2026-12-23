using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using ExtensionConfigUi.Ui.Host;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Ui.Host;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class HostWindowLockTests
{
    [DllImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindowEnabled(IntPtr window);

    // A window that is never shown still has a handle, which Windows can disable.
    private static IntPtr NewWindow() => new WindowInteropHelper(new Window()).EnsureHandle();

    [Test]
    public void Lock_DisablesTheWindowAndDisposeEnablesIt()
    {
        IntPtr window = NewWindow();

        var hostLock = new HostWindowLock(window);
        Assert.That(IsWindowEnabled(window), Is.False);
        hostLock.Dispose();
        hostLock.Dispose();

        Assert.That(IsWindowEnabled(window), Is.True);
    }

    [Test]
    public void Lock_DoesNotEnableAWindowThatWasDisabledBefore()
    {
        IntPtr window = NewWindow();
        using var first = new HostWindowLock(window);

        new HostWindowLock(window).Dispose();

        Assert.That(IsWindowEnabled(window), Is.False);
    }
}
