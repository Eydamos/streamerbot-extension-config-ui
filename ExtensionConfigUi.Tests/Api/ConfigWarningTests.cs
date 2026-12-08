using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api;

[TestFixture]
public class ConfigWarningTests
{
    private const ConfigWarningCode _anyCode = ConfigWarningCode.InvalidValue;

    [Test]
    public void Constructor_StoresCodeMessageAndKey()
    {
        var warning = new ConfigWarning(_anyCode, "The value was replaced.", "volume");

        Assert.That(warning.Code, Is.EqualTo(_anyCode));
        Assert.That(warning.Message, Is.EqualTo("The value was replaced."));
        Assert.That(warning.Key, Is.EqualTo("volume"));
    }

    [Test]
    public void Constructor_StoresTheArguments_AndHasNoneByDefault()
    {
        var withArgs = new ConfigWarning(_anyCode, "Message.", null, "a", "b");
        var without = new ConfigWarning(_anyCode, "Message.", "volume");

        Assert.That(withArgs.Args, Is.EqualTo(new List<string> { "a", "b" }));
        Assert.That(without.Args, Is.Empty);
    }

    [Test]
    public void Constructor_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new ConfigWarning(_anyCode, "Message.", null, null!));
    }

    [Test]
    public void Constructor_WithoutKey_HasNoKey()
    {
        var warning = new ConfigWarning(_anyCode, "The stored JSON was unreadable.");

        Assert.That(warning.Key, Is.Null);
    }

    [Test]
    public void Constructor_WithNullMessage_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ConfigWarning(_anyCode, null!));
    }

    [Test]
    public void ToString_WithKey_PutsTheKeyInBracketsFirst()
    {
        var warning = new ConfigWarning(_anyCode, "Replaced.", "volume");

        Assert.That(warning.ToString(), Is.EqualTo("[volume] Replaced."));
    }

    [Test]
    public void ToString_WithoutKey_IsTheMessage()
    {
        var warning = new ConfigWarning(_anyCode, "Replaced.");

        Assert.That(warning.ToString(), Is.EqualTo("Replaced."));
    }
}
