using System.Globalization;
using System.Windows;
using ExtensionConfigUi.Ui.Converters;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Ui.Converters;

/// <summary>The templates hide a help text, a subtitle, a symbol or a switch with this converter while the value is missing.</summary>
[TestFixture]
public class EmptyToCollapsedConverterTests
{
    private static object Convert(object value) =>
        new EmptyToCollapsedConverter().Convert(value, typeof(Visibility), null!, CultureInfo.InvariantCulture);

    [Test]
    public void NullAndAnEmptyText_AreCollapsed()
    {
        Assert.That(Convert(null!), Is.EqualTo(Visibility.Collapsed));
        Assert.That(Convert(string.Empty), Is.EqualTo(Visibility.Collapsed));
    }

    [Test]
    public void ATextOrAnObject_IsVisible()
    {
        Assert.That(Convert("Help"), Is.EqualTo(Visibility.Visible));
        Assert.That(Convert(" "), Is.EqualTo(Visibility.Visible), "a space is a value");
        Assert.That(Convert(new object()), Is.EqualTo(Visibility.Visible));
    }
}
