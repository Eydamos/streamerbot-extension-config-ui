using System.Collections.Generic;
using ExtensionConfigUi.ViewModels.Fields;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.ViewModels.Fields;

[TestFixture]
public class ChangeTrackerTests
{
    [Test]
    public void WithoutAStoredValue_EveryStateDiffersAndNothingIsNew()
    {
        var tracker = new ChangeTracker(Equals);

        Assert.That(tracker.HasStored, Is.False);
        Assert.That(tracker.IsNew, Is.False);
        Assert.That(tracker.DiffersFromStored("a"), Is.True);
    }

    [Test]
    public void DiffersFromStored_ComparesWithTheStoredValue()
    {
        var tracker = new ChangeTracker(Equals);
        tracker.Store(new StoredBaseline("a", false, false));

        Assert.That(tracker.HasStored, Is.True);
        Assert.That(tracker.DiffersFromStored("a"), Is.False);
        Assert.That(tracker.DiffersFromStored("b"), Is.True);
    }

    [Test]
    public void DiffersFromStored_AReplacedValueAlwaysDiffers()
    {
        var tracker = new ChangeTracker(Equals);
        tracker.Store(new StoredBaseline("a", true, true));

        Assert.That(tracker.DiffersFromStored("a"), Is.True);
        Assert.That(tracker.IsNew, Is.True);
    }

    [Test]
    public void HasChangesSinceOpen_ChangingAndChangingBackIsNoChange()
    {
        var tracker = new ChangeTracker(Equals);
        tracker.Open("a");

        Assert.That(tracker.HasChangesSinceOpen("a"), Is.False);
        Assert.That(tracker.HasChangesSinceOpen("b"), Is.True);
        Assert.That(tracker.HasChangesSinceOpen("a"), Is.False);
    }

    [Test]
    public void HasChangesSinceOpen_UsesTheComparisonOfTheField()
    {
        var tracker = new ChangeTracker((first, second) => ((string)first!).Length == ((string)second!).Length);
        tracker.Open("ab");

        Assert.That(tracker.HasChangesSinceOpen("cd"), Is.False);
        Assert.That(tracker.HasChangesSinceOpen("abc"), Is.True);
    }
}
