using System;
using ExtensionConfigUi.ViewModels.Dialogs;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Dialogs;

[TestFixture]
public class MessageDialogViewModelTests
{
    [Test]
    public void Discard_ConfirmsWithDiscardAndClosesWithKeepEditing()
    {
        var model = MessageDialogViewModel.Discard(English);

        Assert.That(model.Title, Is.EqualTo("Discard the changes?"));
        Assert.That(model.Message, Does.Contain("not saved"));
        Assert.That(model.PrimaryText, Is.EqualTo("Discard"));
        Assert.That(model.CloseText, Is.EqualTo("Keep editing"));
    }

    [Test]
    public void Backup_NamesBothVariablesAndHasOnlyOk()
    {
        var model = MessageDialogViewModel.Backup(German, "timer", "timer_backup");

        Assert.That(model.Title, Is.EqualTo("Alte Daten gesichert"));
        Assert.That(model.Message, Does.Contain("„timer“").And.Contain("„timer_backup“"));
        Assert.That(model.PrimaryText, Is.Empty);
        Assert.That(model.CloseText, Is.EqualTo("OK"));
    }

    [Test]
    public void Factories_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => MessageDialogViewModel.Discard(null!));
        Assert.Throws<ArgumentNullException>(() => MessageDialogViewModel.Backup(null!, "a", "b"));
    }
}
