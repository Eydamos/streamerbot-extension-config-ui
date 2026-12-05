using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Fields.Choices;
using ExtensionConfigUi.ViewModels.Fields.Numbers;
using ExtensionConfigUi.ViewModels.Fields.Temporal;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Fields;

[TestFixture]
public class FieldViewModelFactoryTests
{
    [Test]
    public void Create_MakesTheViewModelOfEveryTypeOfField()
    {
        Assert.That(FieldViewModelFactory.Create(TextField("a"), English), Is.TypeOf<TextFieldViewModel>());
        Assert.That(FieldViewModelFactory.Create(Integer("a"), English), Is.TypeOf<NumberFieldViewModel>());
        Assert.That(FieldViewModelFactory.Create(Decimal("a"), English), Is.TypeOf<NumberFieldViewModel>());
        Assert.That(FieldViewModelFactory.Create(Bool("a"), English), Is.TypeOf<BoolFieldViewModel>());
        Assert.That(FieldViewModelFactory.Create(Choice("a", null, "x"), English), Is.TypeOf<ChoiceFieldViewModel>());
        Assert.That(
            FieldViewModelFactory.Create(MultiChoice("a", false, null, null, null, "x"), English),
            Is.TypeOf<MultiChoiceFieldViewModel>()
        );
        Assert.That(FieldViewModelFactory.Create(Time("a"), English), Is.TypeOf<TimeFieldViewModel>());
        Assert.That(FieldViewModelFactory.Create(Date("a"), English), Is.TypeOf<DateFieldViewModel>());
        Assert.That(FieldViewModelFactory.Create(DateTimeField("a"), English), Is.TypeOf<DateTimeFieldViewModel>());
        Assert.That(FieldViewModelFactory.Create(Duration("a"), English), Is.TypeOf<DurationFieldViewModel>());
    }

    [Test]
    public void Create_RejectsNullAndUnknownTypes()
    {
        Assert.Throws<ArgumentNullException>(() => FieldViewModelFactory.Create(null!, English));
        Assert.Throws<ArgumentNullException>(() => FieldViewModelFactory.Create(TextField("a"), null!));
        Assert.Throws<ArgumentException>(() => FieldViewModelFactory.Create(new UnknownField(), English));
    }

    private sealed class UnknownField : FieldNode
    {
        public UnknownField()
            : base("unknown", Localized("unknown"), null, true) { }
    }
}
