using System;
using System.IO;
using ExtensionConfigUi.Host;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Host;

[TestFixture]
public class HostSettingsTests
{
    private string _folder = string.Empty;

    [SetUp]
    public void CreateFolder()
    {
        _folder = Path.Combine(Path.GetTempPath(), "ConfigUiHostSettings_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(_folder, "data"));
    }

    [TearDown]
    public void DeleteFolder() => Directory.Delete(_folder, true);

    private void WriteSettings(string text) => File.WriteAllText(Path.Combine(_folder, "data", "settings.json"), text);

    [TestCase("{\"useDarkMode\":true}", true)]
    [TestCase("{\"useDarkMode\":false}", false)]
    [TestCase("{\"other\":1,\"useDarkMode\":false,\"more\":[1,2]}", false)]
    public void ParseUseDarkMode_ReadsTheEntry(string json, bool expected)
    {
        Assert.That(HostSettings.ParseUseDarkMode(json), Is.EqualTo(expected));
    }

    [TestCase("{}")]
    [TestCase("{\"useDarkMode\":\"yes\"}")]
    [TestCase("{\"useDarkMode\":null}")]
    [TestCase("[1,2]")]
    [TestCase("not json")]
    [TestCase("")]
    public void ParseUseDarkMode_ReturnsNullIfThereIsNoUsableEntry(string json)
    {
        Assert.That(HostSettings.ParseUseDarkMode(json), Is.Null);
    }

    [Test]
    public void ReadUseDarkMode_ReadsTheFileOfTheHostFolder()
    {
        WriteSettings("{\"useDarkMode\":false}");

        Assert.That(HostSettings.ReadUseDarkMode(_folder), Is.False);
    }

    [Test]
    public void ReadUseDarkMode_ReturnsNullWithoutAFileOrWithoutAFolder()
    {
        Assert.That(HostSettings.ReadUseDarkMode(_folder), Is.Null);
        Assert.That(HostSettings.ReadUseDarkMode(null), Is.Null);
        Assert.That(HostSettings.ReadUseDarkMode(string.Empty), Is.Null);
        Assert.That(HostSettings.ReadUseDarkMode(Path.Combine(_folder, "does", "not", "exist")), Is.Null);
    }

    [Test]
    public void ReadUseDarkMode_ReturnsNullForAFileThatIsNotReadable()
    {
        WriteSettings("{ broken");

        Assert.That(HostSettings.ReadUseDarkMode(_folder), Is.Null);
    }

    [Test]
    public void UseDarkMode_TheChoiceOfStreamerBotWinsOverWindows()
    {
        WriteSettings("{\"useDarkMode\":true}");
        Assert.That(HostSettings.UseDarkMode(_folder), Is.True);
        WriteSettings("{\"useDarkMode\":false}");

        Assert.That(HostSettings.UseDarkMode(_folder), Is.False);
    }

    [Test]
    public void UseDarkMode_WithoutAChoiceItNeverThrows()
    {
        Assert.DoesNotThrow(() => HostSettings.UseDarkMode(_folder));
        Assert.DoesNotThrow(() => HostSettings.UseDarkMode(null));
    }
}
