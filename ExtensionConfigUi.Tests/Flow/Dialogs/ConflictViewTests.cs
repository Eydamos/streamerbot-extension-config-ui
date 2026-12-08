using System;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Storage.Writing;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Flow.Dialogs;

[TestFixture]
public class ConflictViewTests
{
    [Test]
    public void Constructor_KeepsTheValues()
    {
        ConfigConflict[] conflicts = new[] { new ConfigConflict("demo", "bob.other", "anna.demo") };

        var view = new ConflictView("Demo", conflicts, canKeep: true);

        Assert.That(view.Title, Is.EqualTo("Demo"));
        Assert.That(view.Conflicts, Is.SameAs(conflicts));
        Assert.That(view.CanKeep, Is.True);
    }

    [Test]
    public void Constructor_WithoutTitleOrConflicts_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new ConflictView(null!, Array.Empty<ConfigConflict>(), false));
        Assert.Throws<ArgumentNullException>(() => _ = new ConflictView("Demo", null!, false));
    }

    [Test]
    public void Constructor_WithoutConflicts_Throws()
    {
        Assert.Throws<ArgumentException>(() => _ = new ConflictView("Demo", Array.Empty<ConfigConflict>(), false));
    }
}
