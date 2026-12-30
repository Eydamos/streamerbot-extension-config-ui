using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api;

[TestFixture]
public class ConfigUiResultFactoryTests
{
    private static readonly string[] _variables = { "demo", "demo_schema" };

    private static readonly ConfigWarning[] _warnings = { new(ConfigWarningCode.InvalidValue, "Replaced.", "volume") };

    [Test]
    public void Saved_KeepsTheWarningsAndSetsNothingElse()
    {
        var result = ConfigUiResult.Saved(_warnings);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Saved));
        Assert.That(result.Warnings, Is.EqualTo(_warnings));
        Assert.That(result.Message, Is.Null);
        Assert.That(result.Conflicts, Is.Empty);
        Assert.That(result.InstalledVersion, Is.Null);
        Assert.That(result.RequiredVersion, Is.Null);
    }

    [Test]
    public void Cancelled_HasNoMessage()
    {
        var result = ConfigUiResult.Cancelled(_warnings);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Cancelled));
        Assert.That(result.Message, Is.Null);
    }

    [Test]
    public void Conflict_NamesEachVariableWithItsOwners()
    {
        var result = ConfigUiResult.Conflict(
            "Taken.",
            new[]
            {
                new ConfigConflict("demo", "bob.other", "anna.demo"),
                new ConfigConflict("demo_schema", null, "anna.demo"),
            },
            _warnings
        );

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Conflict));
        Assert.That(result.Message, Is.EqualTo("Taken."));
        Assert.That(result.Conflicts.Select(conflict => conflict.Variable), Is.EqualTo(_variables));
        Assert.That(result.Conflicts[1].StoredAuthor, Is.Null);
    }

    [Test]
    public void Failed_KeepsTheMessage()
    {
        var result = ConfigUiResult.Failed("Writing failed.", _warnings);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Failed));
        Assert.That(result.Message, Is.EqualTo("Writing failed."));
        Assert.That(result.Warnings, Is.EqualTo(_warnings));
    }

    [Test]
    public void LibraryTooOld_SetsBothVersions()
    {
        var result = ConfigUiResult.LibraryTooOld("Too old.", "0.4.0", "format 2.0.0");

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.LibraryTooOld));
        Assert.That(result.InstalledVersion, Is.EqualTo("0.4.0"));
        Assert.That(result.RequiredVersion, Is.EqualTo("format 2.0.0"));
        Assert.That(result.Warnings, Is.Empty);
    }
}
