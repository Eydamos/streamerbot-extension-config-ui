using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Schema;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Reading;
using ExtensionConfigUi.Storage.Writing;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.Storage;

[TestFixture]
public class ConfigStorageWriteTests
{
    private static readonly string[] _firstWrites = { "demo_schema", "demo" };
    private static readonly string[] _backupFirstWrites = { "demo_backup", "demo_schema", "demo" };
    private static readonly string[] _backupOnlyWrite = { "demo_backup" };
    private static readonly string[] _bothConflicts = { "demo", "demo_schema" };
    private static readonly string[] _schemaOnlyWrite = { "demo_schema" };

    private static ConfigValues Values() => ConfigValues.Defaults(StorageTestData.Description);

    private static WriteResult Write(
        FakeVariableStore store,
        ConflictResolution resolution = ConflictResolution.None
    ) => new ConfigStorage(store).Write(StorageTestData.Description, Values(), resolution);

    private static IEnumerable<ConfigWarningCode> Codes(WriteResult result) => result.Warnings.Select(w => w.Code);

    [Test]
    public void Write_NothingStored_WritesSchemaFirstThenValues()
    {
        var store = new FakeVariableStore();

        WriteResult result = Write(store);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(result.Message, Is.Null);
        Assert.That(result.Warnings, Is.Empty);
        Assert.That(store.Writes(), Is.EqualTo(_firstWrites));
        Assert.That(store.Warnings, Is.Empty);
    }

    [Test]
    public void Write_WrittenTexts_CanBeReadAgainThroughTheStore()
    {
        var store = new FakeVariableStore();
        Write(store);

        ReadResult readResult = new ConfigStorage(store).Read(StorageTestData.Description);
        SchemaReadResult schema = SchemaReader.Read(store.Peek("demo_schema"));

        Assert.That(readResult.Status, Is.EqualTo(ReadStatus.Ready));
        Assert.That(readResult.Owners!.HasConflict, Is.False);
        Assert.That(readResult.Owners.StoredValues!.Status, Is.EqualTo(ValuesReadStatus.Ok));
        Assert.That(readResult.Owners.StoredValues.Values["greeting"], Is.EqualTo("Hello"));
        Assert.That(schema.Status, Is.EqualTo(SchemaReadStatus.Ok));
    }

    [Test]
    public void Write_OurOwnConfig_IsOverwrittenWithoutBackup()
    {
        FakeVariableStore store = StorageTestData.OurStore();

        WriteResult result = Write(store);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(result.Warnings, Is.Empty);
        Assert.That(store.Peek("demo_backup"), Is.Null);
        Assert.That(store.Writes(), Is.EqualTo(_firstWrites));
    }

    [Test]
    public void Write_ForeignValuesWithoutAnswer_IsAConflictAndWritesNothing()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("1.0.0", "bob.other"));

        WriteResult result = Write(store);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Conflict));
        Assert.That(result.Message, Is.Not.Empty);
        Assert.That(result.Conflicts, Has.Count.EqualTo(1));
        Assert.That(result.Conflicts[0].Variable, Is.EqualTo("demo"));
        Assert.That(result.Conflicts[0].StoredAuthor, Is.EqualTo("bob.other"));
        Assert.That(result.Conflicts[0].NewAuthor, Is.EqualTo("anna.demo"));
        Assert.That(store.Writes(), Is.Empty);
        Assert.That(store.Warnings, Is.Empty, "a conflict is a normal case and not logged");
    }

    [Test]
    public void Write_UnknownSchemaAndForeignValues_ReportsBothConflicts()
    {
        FakeVariableStore store = new FakeVariableStore()
            .With("demo", StorageTestData.Values("1.0.0", "bob.other"))
            .With("demo_schema", "42");

        WriteResult result = Write(store);

        Assert.That(result.Conflicts.Select(c => c.Variable), Is.EqualTo(_bothConflicts));
        Assert.That(result.Conflicts[0].StoredAuthor, Is.EqualTo("bob.other"));
        Assert.That(result.Conflicts[1].StoredAuthor, Is.Null);
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void Write_OurValuesAndForeignSchema_IsAConflict()
    {
        FakeVariableStore store = new FakeVariableStore()
            .With("demo", StorageTestData.OurValues())
            .With("demo_schema", StorageTestData.Values("1.0.0", "bob.other"));

        WriteResult result = Write(store);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Conflict));
        Assert.That(result.Conflicts.Select(c => c.Variable), Is.EqualTo(_schemaOnlyWrite));
    }

    [Test]
    public void Write_KeepStoredValuesOfForeignValues_WritesWithoutBackup()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("1.0.0", "bob.other"));

        WriteResult result = Write(store, ConflictResolution.KeepStoredValues);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(result.Warnings, Is.Empty);
        Assert.That(store.Peek("demo_backup"), Is.Null);
        Assert.That(store.Writes(), Is.EqualTo(_firstWrites));
        Assert.That(store.Peek("demo"), Does.Contain("\"$author\":\"anna.demo\""));
    }

    [Test]
    public void Write_ReplaceForeignValues_BacksUpFirstAndWarnsOnce()
    {
        string old = StorageTestData.Values("1.0.0", "bob.other");
        FakeVariableStore store = new FakeVariableStore().With("demo", old);

        WriteResult result = Write(store, ConflictResolution.ReplaceStoredValues);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(store.Writes(), Is.EqualTo(_backupFirstWrites));
        Assert.That(store.Peek("demo_backup"), Is.EqualTo(old));
        Assert.That(Codes(result), Is.EqualTo(new[] { ConfigWarningCode.BackupCreated }));
        Assert.That(string.Join("|", result.Warnings[0].Args), Is.EqualTo("demo|demo_backup"));
        Assert.That(store.Warnings, Has.Count.EqualTo(1));
        Assert.That(store.Warnings[0], Does.StartWith("[ExtensionConfigUi] ").And.Contain("demo_backup"));
    }

    [Test]
    public void Write_ReplaceForeignValues_OverwritesAnExistingBackup()
    {
        string old = StorageTestData.Values("1.0.0", "bob.other");
        FakeVariableStore store = new FakeVariableStore().With("demo", old).With("demo_backup", "older backup");

        Write(store, ConflictResolution.ReplaceStoredValues);

        Assert.That(store.Peek("demo_backup"), Is.EqualTo(old));
    }

    [TestCase("42")]
    [TestCase("plain text")]
    public void Write_ReplaceUnknownValues_BacksUpTheText(string old)
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", old);

        WriteResult result = Write(store, ConflictResolution.ReplaceStoredValues);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(store.Peek("demo_backup"), Is.EqualTo(old));
        Assert.That(Codes(result), Does.Contain(ConfigWarningCode.BackupCreated));
    }

    [Test]
    public void Write_KeepStoredValuesOfUnknownValues_StillBacksUp()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", "42");

        Write(store, ConflictResolution.KeepStoredValues);

        Assert.That(store.Peek("demo_backup"), Is.EqualTo("42"));
    }

    [Test]
    public void Write_FormatWithoutAuthor_IsBackedUpLikeUnknownContent()
    {
        string old = StorageTestData.Values("1.0.0", null);
        FakeVariableStore store = new FakeVariableStore().With("demo", old);

        Write(store, ConflictResolution.ReplaceStoredValues);

        Assert.That(store.Peek("demo_backup"), Is.EqualTo(old));
    }

    [Test]
    public void Write_ReplaceWhenOnlyTheSchemaIsForeign_NeedsNoBackup()
    {
        FakeVariableStore store = new FakeVariableStore()
            .With("demo", StorageTestData.OurValues())
            .With("demo_schema", StorageTestData.Values("1.0.0", "bob.other"));

        WriteResult result = Write(store, ConflictResolution.ReplaceStoredValues);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(store.Peek("demo_backup"), Is.Null);
    }

    [Test]
    public void Write_AnswerWithoutConflict_IsIgnoredAndNeedsNoBackup()
    {
        foreach (
            ConflictResolution resolution in new[]
            {
                ConflictResolution.KeepStoredValues,
                ConflictResolution.ReplaceStoredValues,
            }
        )
        {
            FakeVariableStore store = StorageTestData.OurStore();

            WriteResult result = Write(store, resolution);

            Assert.That(result.Status, Is.EqualTo(WriteStatus.Written), resolution.ToString());
            Assert.That(store.Peek("demo_backup"), Is.Null, resolution.ToString());
        }
    }

    [Test]
    public void Write_BackupFails_IsFailedAndNothingElseIsWritten()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", "42").FailSet("demo_backup");

        WriteResult result = Write(store, ConflictResolution.ReplaceStoredValues);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Failed));
        Assert.That(result.Message, Does.StartWith("Saving the config failed:").And.Contain("demo_backup"));
        Assert.That(store.Writes(), Is.EqualTo(_backupOnlyWrite));
        Assert.That(store.Peek("demo"), Is.EqualTo("42"));
        Assert.That(store.Peek("demo_schema"), Is.Null);
    }

    [Test]
    public void Write_SchemaWriteFails_IsFailedAndTheValuesStayUntouched()
    {
        FakeVariableStore store = StorageTestData.OurStore().FailSet("demo_schema");
        string? before = store.Peek("demo");

        WriteResult result = Write(store);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Failed));
        Assert.That(store.Peek("demo"), Is.EqualTo(before));
        Assert.That(store.Writes(), Is.EqualTo(_schemaOnlyWrite));
    }

    [Test]
    public void Write_ValuesWriteFails_RestoresTheOldSchema()
    {
        string oldSchema = StorageTestData.OurSchema() + " ";
        FakeVariableStore store = new FakeVariableStore()
            .With("demo", StorageTestData.OurValues())
            .With("demo_schema", oldSchema)
            .FailSet("demo");

        WriteResult result = Write(store);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Failed));
        Assert.That(result.Message, Does.StartWith("Saving the values failed:").And.Contain("demo"));
        Assert.That(store.Peek("demo_schema"), Is.EqualTo(oldSchema));
        Assert.That(Codes(result), Does.Not.Contain(ConfigWarningCode.RollbackFailed));
    }

    [Test]
    public void Write_ValuesWriteFailsAndNoSchemaBefore_RemovesTheNewSchema()
    {
        FakeVariableStore store = new FakeVariableStore().FailSet("demo");

        WriteResult result = Write(store);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Failed));
        Assert.That(store.Peek("demo_schema"), Is.Null);
        Assert.That(store.Log, Does.Contain("unset:demo_schema"));
    }

    [Test]
    public void Write_RollbackFails_AddsTheWarning()
    {
        FakeVariableStore store = new FakeVariableStore().FailSet("demo").FailUnset("demo_schema");

        WriteResult result = Write(store);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Failed));
        Assert.That(Codes(result), Does.Contain(ConfigWarningCode.RollbackFailed));
        ConfigWarning rollback = result.Warnings.Single(warning => warning.Code == ConfigWarningCode.RollbackFailed);
        Assert.That(rollback.Args[0], Is.EqualTo("demo_schema"));
        Assert.That(rollback.Args, Has.Count.EqualTo(2));
        Assert.That(store.Warnings.Count(line => line.Contains("could not be restored")), Is.EqualTo(1));
    }

    [Test]
    public void Write_FailureAfterABackup_KeepsTheBackupAndReportsIt()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", "42").FailSet("demo");

        WriteResult result = Write(store, ConflictResolution.ReplaceStoredValues);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Failed));
        Assert.That(store.Peek("demo_backup"), Is.EqualTo("42"));
        Assert.That(Codes(result), Does.Contain(ConfigWarningCode.BackupCreated));
    }

    [Test]
    public void Write_FailureOfTheHost_KeepsTheTextOfTheHostApartFromTheMessage()
    {
        FakeVariableStore store = new FakeVariableStore().FailSet("demo");

        WriteResult result = Write(store);

        Assert.That(result.Message, Does.StartWith("Saving the values failed: "));
        string shown = result.Reason!.In(German);
        Assert.That(shown, Is.Not.Empty.And.Not.Contain("Saving the values failed"));
        Assert.That(result.Message, Does.EndWith(shown));
    }

    [Test]
    public void Write_FailureIsLoggedOnce()
    {
        FakeVariableStore store = new FakeVariableStore().FailSet("demo");

        WriteResult result = Write(store);

        Assert.That(store.Warnings.Count(line => line.Contains(result.Message!)), Is.EqualTo(1));
    }

    [Test]
    public void Write_NewerMajor_IsFailedAndWritesNothing()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("2.0.0", "anna.demo"));

        WriteResult result = Write(store, ConflictResolution.ReplaceStoredValues);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Failed));
        Assert.That(result.Message, Does.Contain("newer version of the library"));
        Assert.That(
            result.Reason!.In(German),
            Does.StartWith("Die gespeicherten Daten"),
            "the library translates its own reason"
        );
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void Write_HostThrowsWhileReading_IsFailed()
    {
        FakeVariableStore store = new FakeVariableStore().FailGet("demo");

        WriteResult result = Write(store);

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Failed));
        Assert.That(result.Message, Does.StartWith("Saving the config failed:"));
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void Write_ConflictOnlyAppearsAtSaveTime_IsAConflict()
    {
        var store = new FakeVariableStore();
        var storage = new ConfigStorage(store);
        ReadResult readResult = storage.Read(StorageTestData.Description);
        store.With("demo", "42");

        WriteResult result = storage.Write(StorageTestData.Description, Values(), ConflictResolution.None);

        Assert.That(readResult.Owners!.HasConflict, Is.False);
        Assert.That(result.Status, Is.EqualTo(WriteStatus.Conflict));
    }

    [Test]
    public void Write_OwnerChangedAfterReading_AppliesTheAnswerToTheFreshState()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", "42");
        var storage = new ConfigStorage(store);
        storage.Read(StorageTestData.Description);
        store.With("demo", StorageTestData.Values("1.0.0", "bob.other"));

        WriteResult result = storage.Write(
            StorageTestData.Description,
            Values(),
            ConflictResolution.ReplaceStoredValues
        );

        Assert.That(result.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(store.Peek("demo_backup"), Is.EqualTo(StorageTestData.Values("1.0.0", "bob.other")));
    }

    [Test]
    public void Write_ValuesOfAnotherDescription_Throws()
    {
        ConfigDescription other = ExtensionConfigUi
            .Api.ConfigBuilder.Create("anna", "demo")
            .Version("1.0.0")
            .Text("greeting", f => f.Label("Greeting"))
            .Build()
            .Description;
        var storage = new ConfigStorage(new FakeVariableStore());

        Assert.Throws<ArgumentException>(() =>
            storage.Write(StorageTestData.Description, ConfigValues.Defaults(other), ConflictResolution.None)
        );
    }

    [Test]
    public void Write_WithoutArguments_Throws()
    {
        var storage = new ConfigStorage(new FakeVariableStore());

        Assert.Throws<ArgumentNullException>(() => storage.Write(null!, Values(), ConflictResolution.None));
        Assert.Throws<ArgumentNullException>(() =>
            storage.Write(StorageTestData.Description, null!, ConflictResolution.None)
        );
    }
}
