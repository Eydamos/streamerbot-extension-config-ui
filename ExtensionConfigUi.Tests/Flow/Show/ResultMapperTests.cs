using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Flow.Show;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Writing;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Flow.Show;

[TestFixture]
public class ResultMapperTests
{
    private static readonly ConfigWarning[] _warnings = { new(ConfigWarningCode.InvalidValue, "Replaced.", "volume") };

    [Test]
    public void Map_Saved_KeepsTheWarningsAndSetsNothingElse()
    {
        ConfigUiResult result = ResultMapper.Map(SessionOutcome.Saved(_warnings));

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Saved));
        Assert.That(result.Warnings, Is.EqualTo(_warnings));
        Assert.That(result.Message, Is.Null);
        Assert.That(result.Conflicts, Is.Empty);
        Assert.That(result.InstalledVersion, Is.Null);
        Assert.That(result.RequiredVersion, Is.Null);
    }

    [Test]
    public void Map_Cancelled_HasNoMessage()
    {
        ConfigUiResult result = ResultMapper.Map(SessionOutcome.Cancelled(_warnings));

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Cancelled));
        Assert.That(result.Message, Is.Null);
    }

    [Test]
    public void Map_Conflict_NamesEachVariableWithItsOwners()
    {
        var outcome = SessionOutcome.Conflict(
            new[]
            {
                new ConflictInfo("demo", "bob.other", "anna.demo"),
                new ConflictInfo("demo_schema", null, "anna.demo"),
            },
            _warnings
        );

        ConfigUiResult result = ResultMapper.Map(outcome);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Conflict));
        Assert.That(result.Message, Is.EqualTo(StorageMessages.Conflict));
        Assert.That(result.Conflicts, Has.Count.EqualTo(2));
        Assert.That(result.Conflicts[0].Variable, Is.EqualTo("demo"));
        Assert.That(result.Conflicts[0].StoredAuthor, Is.EqualTo("bob.other"));
        Assert.That(result.Conflicts[0].NewAuthor, Is.EqualTo("anna.demo"));
        Assert.That(result.Conflicts[1].StoredAuthor, Is.Null);
        Assert.That(result.InstalledVersion, Is.Null);
    }

    [Test]
    public void Map_Failed_KeepsTheMessage()
    {
        ConfigUiResult result = ResultMapper.Map(SessionOutcome.Failed("Writing failed.", _warnings));

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Failed));
        Assert.That(result.Message, Is.EqualTo("Writing failed."));
        Assert.That(result.Warnings, Is.EqualTo(_warnings));
    }

    [Test]
    public void Map_LibraryTooOld_SetsBothVersions()
    {
        ConfigUiResult result = ResultMapper.Map(
            SessionOutcome.LibraryTooOld(StorageMessages.LibraryTooOld, "0.4.0", "format 2.0.0")
        );

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.LibraryTooOld));
        Assert.That(result.Message, Is.EqualTo(StorageMessages.LibraryTooOld));
        Assert.That(result.InstalledVersion, Is.EqualTo("0.4.0"));
        Assert.That(result.RequiredVersion, Is.EqualTo("format 2.0.0"));
        Assert.That(result.Warnings, Is.Empty);
    }

    [Test]
    public void Map_EveryStatusOfTheSession_HasAPublicStatusOfTheSameName()
    {
        foreach (SessionStatus status in Enum.GetValues(typeof(SessionStatus)))
        {
            Assert.That(Enum.IsDefined(typeof(ConfigUiStatus), status.ToString()), Is.True, status.ToString());
        }
    }
}
