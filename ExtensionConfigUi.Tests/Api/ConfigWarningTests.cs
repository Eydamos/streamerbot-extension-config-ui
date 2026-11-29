using System;
using ExtensionConfigUi.Api;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api;

[TestFixture]
public class ConfigWarningTests
{
    // The enum starts empty, the codes arrive with the features that raise them.
    private const ConfigWarningCode _anyCode = 0;

    [Test]
    public void Constructor_StoresCodeMessageAndKey()
    {
        var warning = new ConfigWarning(_anyCode, "The value was replaced.", "volume");

        Assert.That(warning.Code, Is.EqualTo(_anyCode));
        Assert.That(warning.Message, Is.EqualTo("The value was replaced."));
        Assert.That(warning.Key, Is.EqualTo("volume"));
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
