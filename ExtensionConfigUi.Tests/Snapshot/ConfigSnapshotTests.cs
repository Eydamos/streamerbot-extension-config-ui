using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Json.Schema;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Snapshot;
using ExtensionConfigUi.Tests.Storage;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Snapshot;

[TestFixture]
public class ConfigSnapshotTests
{
    private static readonly string[] _readOnce = { "get:demo_schema", "get:demo" };
    private static readonly string[] _unreadable = { "UnreadableValues" };
    private static readonly string[] _invalid = { "InvalidValue" };
    private static readonly string[] _mismatch = { "VersionMismatch" };

    private static ConfigSnapshot Load(FakeVariableStore store, string? author = null) =>
        ConfigSnapshot.Load(store, "demo", author);

    private static string[] Codes(ConfigSnapshot snapshot) =>
        snapshot.Warnings.Select(warning => warning.Code.ToString()).ToArray();

    [Test]
    public void Load_OurConfig_HasNoWarningAndReadsTheStoredValues()
    {
        FakeVariableStore store = StorageTestData.OurStore();

        ConfigSnapshot snapshot = Load(store, "anna");

        Assert.That(snapshot.Warnings, Is.Empty);
        Assert.That(snapshot.Values.TryRead("greeting", out string greeting), Is.True);
        Assert.That(greeting, Is.EqualTo("Hello"));
        Assert.That(store.Warnings, Is.Empty);
    }

    [Test]
    public void Load_ReadsEachVariableOnceSchemaFirstAndNeverWrites()
    {
        FakeVariableStore store = StorageTestData.OurStore();

        Load(store);

        Assert.That(store.Log, Is.EqualTo(_readOnce));
    }

    [Test]
    public void Load_NoSchemaAndNoValues_ThrowsNotFoundWithTheName()
    {
        ConfigNotFoundException exception = Assert.Throws<ConfigNotFoundException>(() =>
            Load(new FakeVariableStore())
        )!;

        Assert.That(exception.Message, Does.Contain("'demo'").And.Contain("setup action"));
    }

    [Test]
    public void Load_OnlyValuesWithoutSchema_ThrowsNotFound()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.OurValues());

        Assert.Throws<ConfigNotFoundException>(() => Load(store));
    }

    [TestCase("demo_schema")]
    [TestCase("demo_backup")]
    [TestCase("Demo")]
    public void Load_InvalidConfigName_ThrowsLikeTheBuilder(string name)
    {
        Assert.Throws<ConfigDefinitionException>(() => ConfigSnapshot.Load(StorageTestData.OurStore(), name, null));
    }

    [Test]
    public void Load_InvalidAuthor_Throws()
    {
        Assert.Throws<ConfigDefinitionException>(() => Load(StorageTestData.OurStore(), "Anna.Smith"));
    }

    [Test]
    public void Load_HostFailsWhileReading_ThrowsUnreadableWithTheHostMessage()
    {
        FakeVariableStore store = StorageTestData.OurStore().FailGet("demo");

        ConfigUnreadableException exception = Assert.Throws<ConfigUnreadableException>(() => Load(store))!;

        Assert.That(exception.Message, Does.StartWith("Reading the stored config failed:").And.Contain("get failed"));
    }

    [TestCase("not json")]
    [TestCase("{\"$format\":\"1.0.0\"}")]
    public void Load_UnusableSchema_ThrowsUnreadable(string schema)
    {
        FakeVariableStore store = StorageTestData.OurStore().With("demo_schema", schema);

        ConfigUnreadableException exception = Assert.Throws<ConfigUnreadableException>(() => Load(store))!;

        Assert.That(exception.Message, Does.Contain("'demo'").And.Contain("cannot be used"));
    }

    [Test]
    public void Load_SchemaOfANewerFormat_ThrowsUnreadableAndSaysToUpdate()
    {
        string newer = StorageTestData.OurSchema().Replace("\"$format\":\"1.0.0\"", "\"$format\":\"2.0.0\"");
        FakeVariableStore store = StorageTestData.OurStore().With("demo_schema", newer);

        ConfigUnreadableException exception = Assert.Throws<ConfigUnreadableException>(() => Load(store))!;

        Assert.That(exception.Message, Does.Contain("Update the library"));
    }

    [Test]
    public void Load_ValuesOfANewerFormat_ThrowsUnreadableAndSaysToUpdate()
    {
        FakeVariableStore store = StorageTestData.OurStore().With("demo", StorageTestData.Values("2.0.0", "anna.demo"));

        ConfigUnreadableException exception = Assert.Throws<ConfigUnreadableException>(() => Load(store))!;

        Assert.That(exception.Message, Does.Contain("Update the library"));
    }

    [Test]
    public void Load_SchemaWithoutValues_UsesTheDefaultsAndWarnsOnceWithoutKeyAndLogsIt()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo_schema", StorageTestData.OurSchema());

        ConfigSnapshot snapshot = Load(store);

        ConfigWarning warning = snapshot.Warnings.Single();
        Assert.That(warning.Code, Is.EqualTo(ConfigWarningCode.MissingValues));
        Assert.That(warning.Key, Is.Null);
        Assert.That(warning.Args, Is.EqualTo(new List<string> { "demo" }));
        Assert.That(snapshot.Values.TryRead("greeting", out string greeting), Is.True);
        Assert.That(greeting, Is.EqualTo("Hello"));
        Assert.That(store.Warnings, Has.Count.EqualTo(1));
    }

    [Test]
    public void Load_UnreadableValues_UsesTheDefaultsAndWarns()
    {
        FakeVariableStore store = StorageTestData.OurStore().With("demo", "not json");

        ConfigSnapshot snapshot = Load(store);

        Assert.That(Codes(snapshot), Is.EqualTo(_unreadable));
        Assert.That(snapshot.Values.TryRead("greeting", out string greeting), Is.True);
        Assert.That(greeting, Is.EqualTo("Hello"));
    }

    [Test]
    public void Load_InvalidStoredValue_PassesTheWarningOfTheValuesReader()
    {
        string values = StorageTestData.OurValues().Replace("\"count\":4", "\"count\":\"many\"");
        FakeVariableStore store = StorageTestData.OurStore().With("demo", values);

        Assert.That(Codes(Load(store)), Is.EqualTo(_invalid));
    }

    [Test]
    public void Load_AuthorGivenAndValuesOfSomeoneElse_WarnsAboutTheOwner()
    {
        FakeVariableStore store = StorageTestData
            .OurStore()
            .With("demo", StorageTestData.Values("1.0.0", "bob.other", "1.2.0"));

        ConfigSnapshot snapshot = Load(store, "anna");

        Assert.That(snapshot.Warnings.Select(warning => warning.Code), Does.Contain(ConfigWarningCode.OwnerMismatch));
        Assert.That(store.Warnings, Has.Some.Contain("'bob.other'"));
    }

    [Test]
    public void Load_NoAuthorGiven_DoesNotWarnAboutTheOwner()
    {
        FakeVariableStore store = StorageTestData
            .OurStore()
            .With("demo", StorageTestData.Values("1.0.0", "bob.other", "1.2.0"));

        Assert.That(Codes(Load(store)), Does.Not.Contain("OwnerMismatch"));
    }

    [Test]
    public void Load_AuthorGivenAndTheVariablesAreOurs_DoesNotWarn()
    {
        Assert.That(Load(StorageTestData.OurStore(), "anna").Warnings, Is.Empty);
    }

    [Test]
    public void Load_ValuesAndSchemaOfDifferentVersions_WarnsAboutTheMismatch()
    {
        FakeVariableStore store = StorageTestData
            .OurStore()
            .With("demo", StorageTestData.Values("1.0.0", "anna.demo", "1.0.0"));

        Assert.That(Codes(Load(store)), Is.EqualTo(_mismatch));
    }

    private static FakeVariableStore StoreWithRequiredNick(string values)
    {
        ConfigDescription description = ConfigBuilder
            .Create("anna", "demo")
            .Text("nick", f => f.Label("Nick"))
            .Build()
            .Description;
        return new FakeVariableStore().With("demo_schema", SchemaWriter.Write(description)).With("demo", values);
    }

    [Test]
    public void Load_RequiredFieldThatIsMissingInTheValues_WarnsWithTheKey()
    {
        FakeVariableStore store = StoreWithRequiredNick(
            "{\"$format\":\"1.0.0\",\"$version\":\"1.0.0\",\"$author\":\"anna.demo\"}"
        );

        ConfigSnapshot snapshot = Load(store);

        ConfigWarning warning = snapshot.Warnings.Single();
        Assert.That(warning.Code, Is.EqualTo(ConfigWarningCode.MissingValues));
        Assert.That(warning.Key, Is.EqualTo("nick"));
        Assert.That(snapshot.Values.TryRead("nick", out string _), Is.False);
    }

    [Test]
    public void Load_RequiredFieldStoredAsEmpty_WarnsOnlyOnceAsInvalid()
    {
        FakeVariableStore store = StoreWithRequiredNick(
            "{\"$format\":\"1.0.0\",\"$version\":\"1.0.0\",\"$author\":\"anna.demo\",\"nick\":null}"
        );

        Assert.That(Codes(Load(store)), Is.EqualTo(_invalid));
    }

    [Test]
    public void Load_EveryWarning_IsLoggedExactlyOnce()
    {
        FakeVariableStore store = StorageTestData
            .OurStore()
            .With("demo", StorageTestData.Values("1.0.0", "bob.other", "1.0.0"));

        ConfigSnapshot snapshot = Load(store, "anna");

        Assert.That(snapshot.Warnings, Has.Count.GreaterThan(1));
        Assert.That(store.Warnings, Has.Count.EqualTo(snapshot.Warnings.Count));
        Assert.That(store.Warnings, Is.Unique);
    }
}
