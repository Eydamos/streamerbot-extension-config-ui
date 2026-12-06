using System;
using ExtensionConfigUi.ViewModels.Library;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Library;

[TestFixture]
public class MessageViewModelTests
{
    [Test]
    public void LibraryTooOld_HoldsTheVersionsAndTheLink_InEnglish()
    {
        var texts = MessageViewModel.LibraryTooOld(English, "0.4.0", "1.2.0");

        Assert.That(texts.Title, Is.EqualTo("Update needed"));
        Assert.That(texts.Message, Does.Contain("dlls"));
        Assert.That(texts.Lines, Has.Count.EqualTo(2));
        Assert.That(texts.Lines[0], Is.EqualTo("Installed version: 0.4.0"));
        Assert.That(texts.Lines[1], Is.EqualTo("Required version: 1.2.0"));
        Assert.That(texts.LinkText, Is.EqualTo("Download the new version"));
        Assert.That(texts.LinkAddress, Is.EqualTo(MessageViewModel.DownloadAddress));
        Assert.That(texts.Details, Is.Null);
        Assert.That(texts.IsCritical, Is.False);
        Assert.That(texts.CloseText, Is.EqualTo("Close"));
    }

    [Test]
    public void LibraryTooOld_IsInGerman_ForAGermanUser()
    {
        var texts = MessageViewModel.LibraryTooOld(German, "0.4.0", "format 2.0.0");

        Assert.That(texts.Title, Is.EqualTo("Aktualisierung nötig"));
        Assert.That(texts.Lines[0], Is.EqualTo("Installierte Version: 0.4.0"));
        Assert.That(texts.Lines[1], Is.EqualTo("Benötigte Version: format 2.0.0"));
        Assert.That(texts.CloseText, Is.EqualTo("Schließen"));
    }

    [Test]
    public void Failed_HoldsTheReasonAndHasNoLink()
    {
        var texts = MessageViewModel.Failed(English, "Reading failed.");

        Assert.That(texts.Title, Is.EqualTo("The configuration could not be opened"));
        Assert.That(texts.Details, Is.EqualTo("Details: Reading failed."));
        Assert.That(texts.Lines, Is.Empty);
        Assert.That(texts.LinkText, Is.Null);
        Assert.That(texts.LinkAddress, Is.Null);
        Assert.That(texts.IsCritical, Is.True);
    }

    [Test]
    public void TheFactories_RejectNoTextsAndNoValues()
    {
        Assert.Throws<ArgumentNullException>(() => _ = MessageViewModel.LibraryTooOld(null!, "1", "2"));
        Assert.Throws<ArgumentNullException>(() => _ = MessageViewModel.LibraryTooOld(English, null!, "2"));
        Assert.Throws<ArgumentNullException>(() => _ = MessageViewModel.LibraryTooOld(English, "1", null!));
        Assert.Throws<ArgumentNullException>(() => _ = MessageViewModel.Failed(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => _ = MessageViewModel.Failed(English, null!));
    }
}
