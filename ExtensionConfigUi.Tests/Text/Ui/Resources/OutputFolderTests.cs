using System;
using System.IO;
using System.Linq;
using ExtensionConfigUi.Text.Ui;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Text.Ui.Resources;

/// <summary>The library is one DLL: all languages are embedded, there is no satellite DLL and no folder per language.</summary>
[TestFixture]
public class OutputFolderTests
{
    [Test]
    public void TheLibrary_HasNoSatelliteDll()
    {
        string[] satellites = Directory.GetFiles(
            AppContext.BaseDirectory,
            "ExtensionConfigUi.resources.dll",
            SearchOption.AllDirectories
        );

        Assert.That(satellites, Is.Empty);
    }

    [Test]
    public void EveryLanguage_IsEmbeddedInTheLibrary()
    {
        string[] names = typeof(UiLocalizer).Assembly.GetManifestResourceNames();

        Assert.That(names, Does.Contain("ExtensionConfigUi.Resources.Strings.resources"));
        Assert.That(names, Does.Contain("ExtensionConfigUi.Resources.Strings.de.resources"));
        Assert.That(names.Where(name => name.Contains("Strings")), Has.All.EndsWith(".resources"));
    }
}
