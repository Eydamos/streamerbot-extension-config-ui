using System;
using ExtensionConfigUi.ViewModels.Library;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Library;

[TestFixture]
public class LibraryTooOldViewModelTests
{
    [Test]
    public void TheTexts_HoldTheVersions_InEnglish()
    {
        var texts = new LibraryTooOldViewModel(English, "0.4.0", "1.2.0");

        Assert.That(texts.Title, Is.EqualTo("Update needed"));
        Assert.That(texts.Message, Does.Contain("dlls"));
        Assert.That(texts.InstalledText, Is.EqualTo("Installed version: 0.4.0"));
        Assert.That(texts.RequiredText, Is.EqualTo("Required version: 1.2.0"));
        Assert.That(texts.DownloadText, Is.EqualTo("Download the new version"));
        Assert.That(texts.CloseText, Is.EqualTo("Close"));
    }

    [Test]
    public void TheTexts_AreInGerman_ForAGermanUser()
    {
        var texts = new LibraryTooOldViewModel(German, "0.4.0", "format 2.0.0");

        Assert.That(texts.Title, Is.EqualTo("Aktualisierung nötig"));
        Assert.That(texts.InstalledText, Is.EqualTo("Installierte Version: 0.4.0"));
        Assert.That(texts.RequiredText, Is.EqualTo("Benötigte Version: format 2.0.0"));
        Assert.That(texts.CloseText, Is.EqualTo("Schließen"));
    }

    [Test]
    public void TheConstructor_RejectsNoTextsAndNoVersions()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new LibraryTooOldViewModel(null!, "1", "2"));
        Assert.Throws<ArgumentNullException>(() => _ = new LibraryTooOldViewModel(English, null!, "2"));
        Assert.Throws<ArgumentNullException>(() => _ = new LibraryTooOldViewModel(English, "1", null!));
    }
}
