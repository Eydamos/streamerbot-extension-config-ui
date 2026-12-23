using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.ViewModels.Fields;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Fields;

[TestFixture]
public class BoolFieldViewModelTests
{
    [Test]
    public void Load_SetsTheValue_AndNullMeansOff()
    {
        var field = new BoolFieldViewModel(Bool("b"), English);

        field.Load(true);
        Assert.That(field.Value, Is.True);
        field.Load(null);

        Assert.That(field.Value, Is.False);
    }

    [Test]
    public void TryGetValue_IsABool()
    {
        var field = new BoolFieldViewModel(Bool("b"), English);
        field.Load(true);

        Assert.That(field.TryGetValue(out object? value), Is.True);
        Assert.That(value, Is.True);
    }

    [Test]
    public void Value_ChangeIsTrackedAndAnEmptyBoolIsNoError()
    {
        var field = new BoolFieldViewModel(Bool("b"), English);
        field.Load(false);

        field.Value = true;

        Assert.That(field.HasChangesSinceOpen, Is.True);
        Assert.That(field.Validate(), Is.Null);
        field.Value = false;
        Assert.That(field.HasChangesSinceOpen, Is.False);
    }

    [Test]
    public void AsCheckbox_ComesFromTheModel()
    {
        var node = new BoolFieldNode("b", Localized("b"), null, false, true);

        Assert.That(new BoolFieldViewModel(node, English).AsCheckbox, Is.True);
        Assert.That(new BoolFieldViewModel(Bool("b"), English).AsCheckbox, Is.False);
    }
}
