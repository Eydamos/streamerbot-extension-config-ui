using System.Windows.Controls;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests;

[TestFixture]
public class SmokeTests
{
    [Test]
    public void ExtensionAssembly_CanBeLoaded()
    {
        var assembly = System.Reflection.Assembly.Load("ExtensionConfigUi");

        Assert.That(assembly, Is.Not.Null);
    }

    // WPF controls may only be created on an STA thread; this guards the test setup itself.
    [Test, Apartment(System.Threading.ApartmentState.STA)]
    public void WpfControls_CanBeCreatedOnStaThread()
    {
        var button = new Button { Content = "Test" };

        Assert.That(button.Content, Is.EqualTo("Test"));
    }
}
