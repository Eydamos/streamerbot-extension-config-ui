using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api.Results;

[TestFixture]
public class ConfigUiResultTests
{
    private static ConfigUiResult Result(
        ConfigUiStatus status,
        string? message = null,
        IEnumerable<ConfigWarning>? warnings = null,
        IEnumerable<ConfigConflict>? conflicts = null
    ) =>
        new(
            status,
            message,
            warnings ?? Array.Empty<ConfigWarning>(),
            conflicts ?? Array.Empty<ConfigConflict>(),
            null,
            null
        );

    [Test]
    public void IsSaved_IsTrueOnlyForSaved()
    {
        Assert.That(Result(ConfigUiStatus.Saved).IsSaved, Is.True);
        Assert.That(Result(ConfigUiStatus.Cancelled).IsSaved, Is.False);
        Assert.That(Result(ConfigUiStatus.Failed, "Failed.").IsSaved, Is.False);
    }

    [Test]
    public void Constructor_CopiesTheLists()
    {
        var warnings = new List<ConfigWarning> { new(ConfigWarningCode.InvalidValue, "Replaced.") };
        var conflicts = new List<ConfigConflict> { new("demo", null, "anna.demo") };

        ConfigUiResult result = Result(ConfigUiStatus.Conflict, "Conflict.", warnings, conflicts);
        warnings.Clear();
        conflicts.Clear();

        Assert.That(result.Warnings, Has.Count.EqualTo(1));
        Assert.That(result.Conflicts, Has.Count.EqualTo(1));
    }

    [Test]
    public void ToString_IsTheStatus_WithTheMessageIfThereIsOne()
    {
        Assert.That(Result(ConfigUiStatus.Saved).ToString(), Is.EqualTo("Saved"));
        Assert.That(Result(ConfigUiStatus.Failed, "Writing failed.").ToString(), Is.EqualTo("Failed: Writing failed."));
    }

    [Test]
    public void ConflictToString_NamesTheVariableAndTheOwner()
    {
        Assert.That(
            new ConfigConflict("demo_schema", "bob.other", "anna.demo").ToString(),
            Is.EqualTo("demo_schema: bob.other")
        );
        Assert.That(new ConfigConflict("demo", null, "anna.demo").ToString(), Is.EqualTo("demo: unknown owner"));
    }
}
