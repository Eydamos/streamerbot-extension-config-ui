using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Reading;
using ExtensionConfigUi.Storage.Writing;
using ExtensionConfigUi.Tests.Json;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Storage;

/// <summary>Writes and reads through one store, also with a number format that differs from the invariant one.</summary>
[TestFixture]
[SetCulture("de-DE")]
[SetUICulture("de-DE")]
public class ConfigStorageEndToEndTests
{
    private static ConfigDescription Of(string author) =>
        ConfigBuilder
            .Create(author, "demo")
            .Version("1.0.0")
            .Text("greeting", f => f.Label("Greeting").Default("Hello from " + author))
            .Build()
            .Description;

    [TestCaseSource(typeof(ValuesTestData), nameof(ValuesTestData.Examples))]
    public void WriteThenRead_EveryExample_ReturnsTheSavedValues(MethodInfo example)
    {
        ConfigDescription description = ((ConfigDefinition)example.Invoke(null, null)!).Description;
        var store = new FakeVariableStore();
        var storage = new ConfigStorage(store);
        var values = ConfigValues.Defaults(description);

        WriteResult written = storage.Write(description, values, ConflictResolution.None);
        ReadResult readResult = storage.Read(description);

        Assert.That(written.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(readResult.Status, Is.EqualTo(ReadStatus.Ready));
        Assert.That(readResult.Owners!.HasConflict, Is.False);
        Assert.That(ValuesWriter.Write(readResult.Owners.StoredValues!.Values), Is.EqualTo(ValuesWriter.Write(values)));
        Assert.That(readResult.MissingKeys, Is.Empty);
        // A required field without a default is empty in the defaults, reading it back warns. That is all.
        Assert.That(
            readResult.Warnings.Select(warning => warning.Code),
            Is.All.EqualTo(ConfigWarningCode.InvalidValue)
        );
        Assert.That(store.Warnings, Has.Count.EqualTo(readResult.Warnings.Count));
    }

    [Test]
    public void TwoExtensionsWithTheSameVariable_ProtectEachOther()
    {
        ConfigDescription anna = Of("anna");
        ConfigDescription bob = Of("bob");
        var store = new FakeVariableStore();
        var storage = new ConfigStorage(store);
        storage.Write(anna, ConfigValues.Defaults(anna), ConflictResolution.None);
        string annaValues = store.Peek("demo")!;

        ReadResult readResult = storage.Read(bob);
        WriteResult withoutAnswer = storage.Write(bob, ConfigValues.Defaults(bob), ConflictResolution.None);
        WriteResult kept = storage.Write(
            bob,
            readResult.Owners!.StoredValues!.Values,
            ConflictResolution.KeepStoredValues
        );

        Assert.That(readResult.Owners.HasConflict, Is.True);
        Assert.That(withoutAnswer.Status, Is.EqualTo(WriteStatus.Conflict));
        Assert.That(kept.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(kept.Warnings, Is.Empty);
        Assert.That(store.Peek("demo"), Does.Contain("\"$author\":\"bob.demo\""));
        Assert.That(store.Peek("demo")!.Contains("Hello from anna"), Is.True, "the values of anna are kept");

        WriteResult back = storage.Write(anna, ConfigValues.Defaults(anna), ConflictResolution.None);
        WriteResult replaced = storage.Write(anna, ConfigValues.Defaults(anna), ConflictResolution.ReplaceStoredValues);

        Assert.That(back.Status, Is.EqualTo(WriteStatus.Conflict));
        Assert.That(replaced.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(replaced.Warnings, Has.Count.EqualTo(1));
        Assert.That(store.Peek("demo_backup"), Does.Contain("\"$author\":\"bob.demo\""));
        Assert.That(store.Peek("demo"), Is.EqualTo(annaValues));
    }
}
