using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Tests.Flow.Dialogs;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Flow.Session.SessionTestData;
using static ExtensionConfigUi.Tests.Storage.StorageTestData;

namespace ExtensionConfigUi.Tests.Flow.Session;

[TestFixture]
public class ConfigSessionCloseTests
{
    [Test]
    public void Close_WithoutChanges_EndsWithCancelledWithoutDialog()
    {
        FakeVariableStore store = OurStore();
        var dialogs = new FakeDialogs();
        (ConfigSession session, ConfigFormViewModel form) = Opened(store, dialogs);
        List<ConfigUiResult?> finished = RecordFinished(session);

        form.CancelCommand.Execute(null);

        Assert.That(dialogs.DiscardQuestions, Is.Zero);
        Assert.That(finished.Single()!.Status, Is.EqualTo(ConfigUiStatus.Cancelled));
        Assert.That(session.Outcome!.Message, Is.Null);
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void Close_FirstStartWithoutInput_AsksNothing()
    {
        var dialogs = new FakeDialogs();
        (ConfigSession session, _) = Opened(new FakeVariableStore(), dialogs);

        session.RequestClose();

        Assert.That(dialogs.DiscardQuestions, Is.Zero);
        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Cancelled));
    }

    [Test]
    public void Close_AfterKeepValuesWithoutInput_AsksNothing()
    {
        FakeVariableStore store = ForeignStore();
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.KeepValues);
        (ConfigSession session, _) = Opened(store, dialogs);

        session.RequestClose();

        Assert.That(dialogs.DiscardQuestions, Is.Zero);
        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Cancelled));
    }

    [Test]
    public void Close_WithChangesDiscarded_EndsWithCancelled()
    {
        FakeDialogs dialogs = new FakeDialogs().AnswerDiscard(true);
        (ConfigSession session, ConfigFormViewModel form) = Opened(OurStore(), dialogs);
        ChangeGreeting(form, "Hey");

        session.RequestClose();

        Assert.That(dialogs.DiscardQuestions, Is.EqualTo(1));
        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Cancelled));
    }

    [Test]
    public void Close_WithChangesKeptToEdit_StaysOpen()
    {
        FakeDialogs dialogs = new FakeDialogs().AnswerDiscard(false);
        (ConfigSession session, ConfigFormViewModel form) = Opened(OurStore(), dialogs);
        ChangeGreeting(form, "Hey");

        session.RequestClose();

        Assert.That(session.IsFinished, Is.False);
    }

    [Test]
    public void Close_AfterAFailedSave_EndsWithFailedAndItsMessage()
    {
        FakeVariableStore store = FailingStore();
        (ConfigSession session, _) = Opened(store, new FakeDialogs());
        session.Save();

        session.RequestClose();

        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Failed));
        Assert.That(session.Outcome.Message, Does.StartWith("Saving the values failed"));
    }

    [Test]
    public void Close_WhileTheDiscardDialogShows_EndsOnlyOnce()
    {
        FakeDialogs dialogs = new FakeDialogs().AnswerDiscard(true);
        (ConfigSession session, ConfigFormViewModel form) = Opened(OurStore(), dialogs);
        ChangeGreeting(form, "Hey");
        dialogs.WhileOpen = () =>
        {
            session.RequestClose();
            session.Save();
        };
        List<ConfigUiResult?> finished = RecordFinished(session);

        session.RequestClose();

        Assert.That(dialogs.DiscardQuestions, Is.EqualTo(1));
        Assert.That(finished, Has.Count.EqualTo(1));
        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Cancelled));
    }
}
