using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Ownership;
using ExtensionConfigUi.Storage.Reading;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Storage;

[TestFixture]
public class ConfigStorageReadTests
{
    private static readonly string[] _getsOnce = { "get:demo", "get:demo_schema" };

    private static ReadResult Read(FakeVariableStore store) =>
        new ConfigStorage(store).Read(StorageTestData.Description);

    [Test]
    public void Constructor_WithoutStore_Throws()
    {
        Assert.Throws<System.ArgumentNullException>(() => _ = new ConfigStorage(null!));
    }

    [Test]
    public void Read_WithoutDescription_Throws()
    {
        Assert.Throws<System.ArgumentNullException>(() => new ConfigStorage(new FakeVariableStore()).Read(null!));
    }

    [Test]
    public void Read_NothingStored_IsReadyWithDefaultsAndNoWarning()
    {
        var store = new FakeVariableStore();

        ReadResult result = Read(store);

        Assert.That(result.Status, Is.EqualTo(ReadStatus.Ready));
        Assert.That(result.Message, Is.Null);
        Assert.That(result.Owners!.HasConflict, Is.False);
        Assert.That(result.Owners.StoredValues, Is.Null);
        Assert.That(result.MissingKeys, Is.Empty);
        Assert.That(result.ValuesUnreadable, Is.False);
        Assert.That(result.Warnings, Is.Empty);
        Assert.That(store.Warnings, Is.Empty);
    }

    [Test]
    public void Read_OurConfig_ReturnsTheStoredValuesAndReadsEachVariableOnce()
    {
        FakeVariableStore store = StorageTestData.OurStore();

        ReadResult result = Read(store);

        Assert.That(result.Status, Is.EqualTo(ReadStatus.Ready));
        Assert.That(result.Owners!.Values.State, Is.EqualTo(OwnerState.Ours));
        Assert.That(result.Owners.StoredValues!.Status, Is.EqualTo(ValuesReadStatus.Ok));
        Assert.That(result.MissingKeys, Is.Empty);
        Assert.That(result.Warnings, Is.Empty);
        Assert.That(store.Log, Is.EqualTo(_getsOnce));
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void Read_ForeignConfig_ReadsTheValuesAndLeavesTheDecisionToTheUser()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("1.0.0", "bob.other"));

        ReadResult result = Read(store);

        Assert.That(result.Status, Is.EqualTo(ReadStatus.Ready));
        Assert.That(result.Owners!.HasConflict, Is.True);
        Assert.That(result.Owners.StoredValues!.Values["greeting"], Is.EqualTo("Hi"));
        Assert.That(result.ValuesUnreadable, Is.False);
        Assert.That(result.Warnings, Is.Empty);
    }

    [TestCase("42")]
    [TestCase("plain text")]
    [TestCase("{broken")]
    public void Read_UnknownContent_UsesDefaultsAndWarnsAboutTheBackup(string text)
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", text);

        ReadResult result = Read(store);

        Assert.That(result.Status, Is.EqualTo(ReadStatus.Ready));
        Assert.That(result.ValuesUnreadable, Is.True);
        Assert.That(result.Owners!.StoredValues, Is.Null);
        Assert.That(
            result.Warnings.Select(warning => warning.Code),
            Is.EqualTo(new[] { ConfigWarningCode.UnreadableValues })
        );
        Assert.That(result.Warnings[0].Message, Does.Contain("'demo'").And.Contain("backs it up"));
    }

    [Test]
    public void Read_FormatWithoutAuthor_IsUnreadableEvenThoughTheReaderCouldReadIt()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("1.0.0", null));

        ReadResult result = Read(store);

        Assert.That(result.ValuesUnreadable, Is.True);
        Assert.That(result.Warnings.Select(warning => warning.Code), Does.Contain(ConfigWarningCode.UnreadableValues));
        Assert.That(
            result.Warnings.Single(warning => warning.Code == ConfigWarningCode.UnreadableValues).Args,
            Is.EqualTo(new List<string> { "demo" })
        );
    }

    [Test]
    public void Read_NewerMajor_IsLibraryTooOldAndReadsNoFurther()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("2.0.0", "anna.demo"));

        ReadResult result = Read(store);

        Assert.That(result.Status, Is.EqualTo(ReadStatus.LibraryTooOld));
        Assert.That(result.Message, Does.Contain("newer version of the library"));
        Assert.That(result.Owners!.FormatTooNew, Is.True);
        Assert.That(result.Owners.StoredValues, Is.Null);
        Assert.That(result.MissingKeys, Is.Empty);
        Assert.That(result.Warnings, Is.Empty);
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void Read_NewerMajorWithoutAuthor_IsLibraryTooOld()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("2.0.0", null));

        Assert.That(Read(store).Status, Is.EqualTo(ReadStatus.LibraryTooOld));
    }

    [Test]
    public void Read_HostThrows_IsFailedAndLogged()
    {
        FakeVariableStore store = new FakeVariableStore().FailGet("demo_schema");

        ReadResult result = Read(store);

        Assert.That(result.Status, Is.EqualTo(ReadStatus.Failed));
        Assert.That(result.Message, Does.StartWith("Reading the stored config failed:").And.Contain("demo_schema"));
        Assert.That(result.Owners, Is.Null);
        Assert.That(result.ValuesUnreadable, Is.False);
        Assert.That(result.MissingKeys, Is.Empty);
        Assert.That(store.Warnings, Has.Count.EqualTo(1));
        Assert.That(store.Warnings[0], Does.StartWith("[ExtensionConfigUi] Reading the stored config failed:"));
    }

    [Test]
    public void Read_StoredValuesMissAFieldOfTheNewDescription_ReportsTheMissingKeys()
    {
        // greeting is the only stored key, every other field is new for these values.
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("1.0.0", "anna.demo"));

        ReadResult result = Read(store);

        Assert.That(result.MissingKeys, Does.Contain("count").And.Contain("volume"));
        Assert.That(result.MissingKeys, Does.Not.Contain("greeting"));
    }

    [Test]
    public void Read_HigherStoredVersion_WarnsOnceAndLogsIt()
    {
        FakeVariableStore store = new FakeVariableStore().With(
            "demo",
            StorageTestData.Values("1.0.0", "anna.demo", "1.9.0")
        );

        ReadResult result = Read(store);

        Assert.That(
            result.Warnings.Select(warning => warning.Code),
            Does.Contain(ConfigWarningCode.StoredVersionNewer)
        );
        Assert.That(store.Warnings.Count(line => line.Contains("1.9.0")), Is.EqualTo(1));
        ConfigWarning newer = result.Warnings.Single(warning => warning.Code == ConfigWarningCode.StoredVersionNewer);
        Assert.That(string.Join("|", newer.Args), Is.EqualTo("1.9.0|1.2.0"));
    }

    [Test]
    public void Read_LowerStoredVersion_IsSilent()
    {
        FakeVariableStore store = new FakeVariableStore().With(
            "demo",
            StorageTestData.Values("1.0.0", "anna.demo", "1.0.0")
        );

        Assert.That(
            Read(store).Warnings.Select(warning => warning.Code),
            Does.Not.Contain(ConfigWarningCode.StoredVersionNewer)
        );
    }

    [Test]
    public void Read_ValuesAndSchemaWithDifferentVersions_Warns()
    {
        FakeVariableStore store = StorageTestData
            .OurStore()
            .With("demo_schema", StorageTestData.Values("1.0.0", "anna.demo", "1.1.0"));

        ReadResult result = Read(store);

        Assert.That(result.Warnings.Select(warning => warning.Code), Does.Contain(ConfigWarningCode.VersionMismatch));
        ConfigWarning mismatch = result.Warnings.Single(warning => warning.Code == ConfigWarningCode.VersionMismatch);
        Assert.That(mismatch.Args, Has.Count.EqualTo(2));
    }

    [Test]
    public void Read_ReadWarningsOfOurValues_AreKeptAndLoggedOnce()
    {
        FakeVariableStore store = new FakeVariableStore().With(
            "demo",
            "{\"$format\":\"1.0.0\",\"$version\":\"1.2.0\",\"$author\":\"anna.demo\",\"count\":\"many\"}"
        );

        ReadResult result = Read(store);

        Assert.That(result.Warnings.Select(warning => warning.Code), Does.Contain(ConfigWarningCode.InvalidValue));
        Assert.That(store.Warnings, Has.Count.EqualTo(result.Warnings.Count));
        Assert.That(store.Warnings, Is.All.StartsWith("[ExtensionConfigUi] "));
    }

    [Test]
    public void Read_FailingLog_DoesNotThrow()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", "42").FailLog();

        ReadResult result = new ConfigStorage(store).Read(StorageTestData.Description);

        Assert.That(result.Status, Is.EqualTo(ReadStatus.Ready));
        Assert.That(result.Warnings, Is.Not.Empty);
    }
}
