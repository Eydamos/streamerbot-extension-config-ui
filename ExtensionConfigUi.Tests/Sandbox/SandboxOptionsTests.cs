using ExtensionConfigUi.Sandbox;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Sandbox;

/// <summary>The options of the sandbox set the language and the theme for the manual test before a release.</summary>
[TestFixture]
public class SandboxOptionsTests
{
    [Test]
    public void NoOptions_UseTheLanguageAndTheThemeOfWindows()
    {
        var options = SandboxOptions.Parse([], out string? error);

        Assert.That(error, Is.Null);
        Assert.That(options, Is.Not.Null);
        Assert.That(options!.Culture, Is.Null);
        Assert.That(options.Dark, Is.Null);
    }

    [Test]
    public void BothOptions_SetTheCultureAndTheTheme()
    {
        var options = SandboxOptions.Parse(["--theme", "Light", "--culture", "de-DE"], out string? error);

        Assert.That(error, Is.Null);
        Assert.That(options!.Culture!.Name, Is.EqualTo("de-DE"));
        Assert.That(options.Dark, Is.False);
    }

    [Test]
    public void TheDarkTheme_IsTrue()
    {
        var options = SandboxOptions.Parse(["--theme", "dark"], out _);

        Assert.That(options!.Dark, Is.True);
    }

    [TestCase(new[] { "--theme" }, "The option --theme has no value.")]
    [TestCase(new[] { "--theme", "blue" }, "The theme blue is not known. Use dark or light.")]
    [TestCase(new[] { "--culture", "no-such-culture-x" }, "The culture no-such-culture-x is not known.")]
    [TestCase(new[] { "--size", "big" }, "The option --size is not known. Use --culture or --theme.")]
    public void AWrongOption_GivesNoOptionsAndAnError(string[] args, string expected)
    {
        var options = SandboxOptions.Parse(args, out string? error);

        Assert.That(options, Is.Null);
        Assert.That(error, Is.EqualTo(expected));
    }
}
