using System.Linq;
using System.Threading;
using System.Windows.Controls;
using ExtensionConfigUi.Ui.Support;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Ui.Support;

/// <summary>The window code, the sandbox and the window tests find their elements with this walk.</summary>
[TestFixture]
[Apartment(ApartmentState.STA)]
public class VisualTreeTests
{
    [Test]
    public void Descendants_AreInTheOrderOfTheTree_WithoutTheRoot()
    {
        var first = new Border();
        var inner = new TextBlock();
        var second = new StackPanel();
        second.Children.Add(inner);
        var root = new StackPanel();
        root.Children.Add(first);
        root.Children.Add(second);

        Assert.That(VisualTree.Descendants(root).ToArray(), Is.EqualTo(new object[] { first, second, inner }));
    }

    [Test]
    public void Descendants_OfAnElementWithoutChildren_AreEmpty()
    {
        Assert.That(VisualTree.Descendants(new TextBlock()), Is.Empty);
    }
}
