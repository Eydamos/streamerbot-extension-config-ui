using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Storage.Ownership;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Storage.Ownership;

[TestFixture]
public class OwnershipCheckTests
{
    private static readonly string[] _conflictNames = { "demo", "demo_schema" };
    private static readonly string[] _inspectLog = { "get:demo", "get:demo_schema" };

    private static VariableOwner Classify(string? text) =>
        OwnershipCheck.Classify("demo", text, StorageTestData.OwnerId);

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Classify_MissingEmptyOrWhiteSpace_IsMissingAndNoConflict(string? text)
    {
        VariableOwner owner = Classify(text);

        Assert.That(owner.State, Is.EqualTo(OwnerState.Missing));
        Assert.That(owner.IsConflict, Is.False);
        Assert.That(owner.Text, Is.Null);
        Assert.That(owner.Author, Is.Null);
    }

    [Test]
    public void Classify_OurValues_AreOurs()
    {
        VariableOwner owner = Classify(StorageTestData.OurValues());

        Assert.That(owner.State, Is.EqualTo(OwnerState.Ours));
        Assert.That(owner.IsConflict, Is.False);
        Assert.That(owner.Author, Is.EqualTo("anna.demo"));
        Assert.That(owner.VariableName, Is.EqualTo("demo"));
    }

    [Test]
    public void Classify_OurSchema_IsOurs()
    {
        Assert.That(Classify(StorageTestData.OurSchema()).State, Is.EqualTo(OwnerState.Ours));
    }

    [Test]
    public void Classify_OtherAuthor_IsForeign()
    {
        VariableOwner owner = Classify(StorageTestData.Values("1.0.0", "bob.other"));

        Assert.That(owner.State, Is.EqualTo(OwnerState.Foreign));
        Assert.That(owner.IsConflict, Is.True);
        Assert.That(owner.Author, Is.EqualTo("bob.other"));
    }

    [Test]
    public void Classify_AuthorWithOtherCase_IsForeign()
    {
        Assert.That(Classify(StorageTestData.Values("1.0.0", "Anna.Demo")).State, Is.EqualTo(OwnerState.Foreign));
    }

    [Test]
    public void Classify_FormatWithoutAuthor_IsUnknownButKeepsTheMetadata()
    {
        VariableOwner owner = Classify(StorageTestData.Values("1.0.0", null));

        Assert.That(owner.State, Is.EqualTo(OwnerState.Unknown));
        Assert.That(owner.IsConflict, Is.True);
        Assert.That(owner.Author, Is.Null);
        Assert.That(owner.Meta, Is.Not.Null);
    }

    [Test]
    public void Classify_EmptyAuthor_IsUnknownLikeNoAuthor()
    {
        VariableOwner owner = Classify(StorageTestData.Values("1.0.0", ""));

        Assert.That(owner.State, Is.EqualTo(OwnerState.Unknown));
        Assert.That(owner.Author, Is.Null);
    }

    [TestCase("42", Description = "number")]
    [TestCase("plain text")]
    [TestCase("{broken", Description = "broken JSON")]
    [TestCase("[1,2]", Description = "array")]
    [TestCase("{\"volume\":1}", Description = "object without metadata")]
    [TestCase("{\"$format\":\"nope\",\"$author\":\"anna.demo\"}", Description = "format is no version")]
    public void Classify_NotRecognizable_IsUnknownWithTheText(string text)
    {
        VariableOwner owner = Classify(text);

        Assert.That(owner.State, Is.EqualTo(OwnerState.Unknown));
        Assert.That(owner.IsConflict, Is.True);
        Assert.That(owner.Text, Is.EqualTo(text));
        Assert.That(owner.Meta, Is.Null);
        Assert.That(owner.HasNewerFormat, Is.False);
    }

    [Test]
    public void HasNewerFormat_NewerMajor_IsTrueEvenWithoutAuthor()
    {
        Assert.That(Classify(StorageTestData.Values("2.0.0", null)).HasNewerFormat, Is.True);
        Assert.That(Classify(StorageTestData.Values("2.0.0", "anna.demo")).HasNewerFormat, Is.True);
    }

    [Test]
    public void HasNewerFormat_NewerMinor_IsFalse()
    {
        Assert.That(Classify(StorageTestData.Values("1.5.0", "anna.demo")).HasNewerFormat, Is.False);
    }

    [Test]
    public void Inspect_NothingStored_HasNoConflictAndNoValues()
    {
        OwnershipReport report = OwnershipCheck.Inspect(new FakeVariableStore(), StorageTestData.Description);

        Assert.That(report.Values.State, Is.EqualTo(OwnerState.Missing));
        Assert.That(report.Schema.State, Is.EqualTo(OwnerState.Missing));
        Assert.That(report.HasConflict, Is.False);
        Assert.That(report.FormatTooNew, Is.False);
        Assert.That(report.StoredValues, Is.Null);
        Assert.That(report.OwnerId, Is.EqualTo("anna.demo"));
    }

    [Test]
    public void Inspect_OurConfig_ReturnsTheStoredValues()
    {
        FakeVariableStore store = StorageTestData.OurStore();

        OwnershipReport report = OwnershipCheck.Inspect(store, StorageTestData.Description);

        Assert.That(report.HasConflict, Is.False);
        Assert.That(report.StoredValues, Is.Not.Null);
        Assert.That(report.StoredValues!.Status, Is.EqualTo(ValuesReadStatus.Ok));
        Assert.That(store.Log, Is.EqualTo(_inspectLog));
    }

    [Test]
    public void Inspect_ForeignValues_ConflictButStoredValuesStillOffered()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("1.0.0", "bob.other"));

        OwnershipReport report = OwnershipCheck.Inspect(store, StorageTestData.Description);

        Assert.That(report.HasConflict, Is.True);
        Assert.That(report.Values.State, Is.EqualTo(OwnerState.Foreign));
        Assert.That(report.StoredValues, Is.Not.Null);
        Assert.That(report.StoredValues!.Values["greeting"], Is.EqualTo("Hi"));
    }

    [TestCase("42")]
    [TestCase("plain text")]
    public void Inspect_UnknownValues_ConflictWithoutStoredValues(string text)
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", text);

        OwnershipReport report = OwnershipCheck.Inspect(store, StorageTestData.Description);

        Assert.That(report.HasConflict, Is.True);
        Assert.That(report.Values.State, Is.EqualTo(OwnerState.Unknown));
        Assert.That(report.StoredValues, Is.Null);
    }

    [Test]
    public void Inspect_FormatWithoutAuthor_ConflictWithoutStoredValues()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("1.0.0", null));

        OwnershipReport report = OwnershipCheck.Inspect(store, StorageTestData.Description);

        Assert.That(report.HasConflict, Is.True);
        Assert.That(report.StoredValues, Is.Null);
    }

    [Test]
    public void Inspect_ForeignSchemaWithOurValues_IsAConflict()
    {
        FakeVariableStore store = new FakeVariableStore()
            .With("demo", StorageTestData.OurValues())
            .With("demo_schema", StorageTestData.Values("1.0.0", "bob.other"));

        OwnershipReport report = OwnershipCheck.Inspect(store, StorageTestData.Description);

        Assert.That(report.HasConflict, Is.True);
        Assert.That(report.Values.State, Is.EqualTo(OwnerState.Ours));
        Assert.That(report.Schema.State, Is.EqualTo(OwnerState.Foreign));
    }

    [Test]
    public void Inspect_MissingSchemaWithOurValues_IsNoConflict()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.OurValues());

        OwnershipReport report = OwnershipCheck.Inspect(store, StorageTestData.Description);

        Assert.That(report.HasConflict, Is.False);
        Assert.That(report.StoredValues, Is.Not.Null);
    }

    [Test]
    public void Inspect_NewerMajorInValues_IsFormatTooNewWithoutStoredValues()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("2.0.0", "anna.demo"));

        OwnershipReport report = OwnershipCheck.Inspect(store, StorageTestData.Description);

        Assert.That(report.FormatTooNew, Is.True);
        Assert.That(report.StoredValues, Is.Null);
    }

    [Test]
    public void Inspect_NewerMajorInSchema_IsFormatTooNew()
    {
        FakeVariableStore store = new FakeVariableStore()
            .With("demo", StorageTestData.OurValues())
            .With("demo_schema", StorageTestData.Values("2.0.0", "anna.demo"));

        Assert.That(OwnershipCheck.Inspect(store, StorageTestData.Description).FormatTooNew, Is.True);
    }

    [Test]
    public void Inspect_NewerMajorWithForeignOwner_IsStillFormatTooNew()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("2.0.0", "bob.other"));

        Assert.That(OwnershipCheck.Inspect(store, StorageTestData.Description).FormatTooNew, Is.True);
    }

    [Test]
    public void Inspect_NewerMinor_IsNoProblem()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("1.5.0", "anna.demo"));

        OwnershipReport report = OwnershipCheck.Inspect(store, StorageTestData.Description);

        Assert.That(report.FormatTooNew, Is.False);
        Assert.That(report.StoredValues, Is.Not.Null);
    }

    [Test]
    public void Inspect_HostThrows_PassesTheExceptionOn()
    {
        FakeVariableStore store = new FakeVariableStore().FailGet("demo");

        Assert.Throws<System.InvalidOperationException>(() =>
            OwnershipCheck.Inspect(store, StorageTestData.Description)
        );
    }

    [Test]
    public void Conflicting_ListsTheForeignOrUnknownVariablesValuesFirst()
    {
        FakeVariableStore store = new FakeVariableStore()
            .With("demo", StorageTestData.Values("1.0.0", "bob.other"))
            .With("demo_schema", "42");

        OwnershipReport report = OwnershipCheck.Inspect(store, StorageTestData.Description);

        Assert.That(report.Conflicting.Select(owner => owner.VariableName), Is.EqualTo(_conflictNames));
        Assert.That(
            OwnershipCheck.Inspect(StorageTestData.OurStore(), StorageTestData.Description).Conflicting,
            Is.Empty
        );
    }

    [Test]
    public void ValuesUnreadable_OnlyForContentThatIsNotRecognizable()
    {
        Assert.That(Inspect("42").ValuesUnreadable, Is.True);
        Assert.That(Inspect(StorageTestData.Values("1.0.0", null)).ValuesUnreadable, Is.True);
        Assert.That(Inspect(StorageTestData.Values("1.0.0", "bob.other")).ValuesUnreadable, Is.False);
        Assert.That(Inspect(StorageTestData.OurValues()).ValuesUnreadable, Is.False);
        Assert.That(Inspect(null).ValuesUnreadable, Is.False);
    }

    private static OwnershipReport Inspect(string? values)
    {
        var store = new FakeVariableStore();
        if (values is not null)
        {
            store.With("demo", values);
        }

        return OwnershipCheck.Inspect(store, StorageTestData.Description);
    }

    [Test]
    public void OwnerMismatches_OurVariablesAndMissingOnes_GiveNoWarning()
    {
        OwnershipReport ours = OwnershipCheck.Inspect(StorageTestData.OurStore(), StorageTestData.Description);
        OwnershipReport empty = OwnershipCheck.Inspect(new FakeVariableStore(), StorageTestData.Description);

        Assert.That(OwnershipCheck.OwnerMismatches(ours), Is.Empty);
        Assert.That(OwnershipCheck.OwnerMismatches(empty), Is.Empty);
    }

    [Test]
    public void OwnerMismatches_ForeignValues_WarnWithVariableAndOwner()
    {
        FakeVariableStore store = StorageTestData.OurStore().With("demo", StorageTestData.Values("1.0.0", "bob.other"));

        ConfigWarning warning = OwnershipCheck
            .OwnerMismatches(OwnershipCheck.Inspect(store, StorageTestData.Description))
            .Single();

        Assert.That(warning.Code, Is.EqualTo(ConfigWarningCode.OwnerMismatch));
        Assert.That(warning.Message, Is.EqualTo("The variable 'demo' belongs to 'bob.other', not to 'anna.demo'."));
        Assert.That(string.Join("|", warning.Args), Is.EqualTo("demo|bob.other|anna.demo"));
    }

    [Test]
    public void OwnerMismatches_UnknownContentInBothVariables_WarnOncePerVariableAsUnknownOwner()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", "42").With("demo_schema", "text");

        ConfigWarning[] warnings = OwnershipCheck
            .OwnerMismatches(OwnershipCheck.Inspect(store, StorageTestData.Description))
            .ToArray();

        Assert.That(warnings.Select(warning => warning.Message), Has.All.Contain("an unknown owner"));
        Assert.That(warnings, Has.Length.EqualTo(2));
    }
}
