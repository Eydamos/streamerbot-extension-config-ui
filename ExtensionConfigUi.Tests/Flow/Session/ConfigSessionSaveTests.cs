using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Tests.Flow.Dialogs;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.ViewModels.Fields.Numbers;
using ExtensionConfigUi.ViewModels.Form;
using ExtensionConfigUi.ViewModels.Notices;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Flow.Session.SessionTestData;
using static ExtensionConfigUi.Tests.Storage.StorageTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.Flow.Session;

[TestFixture]
public class ConfigSessionSaveTests
{
    private static readonly string _backupName = VariableNames.Backup(Description.Name);

    [Test]
    public void Save_InvalidField_WritesNothingAndStaysOpen()
    {
        FakeVariableStore store = OurStore();
        (ConfigSession session, ConfigFormViewModel form) = Opened(store, new FakeDialogs());
        Field<NumberFieldViewModel>(form, "count").InputText = "99";

        form.SaveCommand.Execute(null);

        Assert.That(store.Writes(), Is.Empty);
        Assert.That(session.IsFinished, Is.False);
    }

    [Test]
    public void Save_Valid_WritesTheValuesAndEndsWithSaved()
    {
        var store = new FakeVariableStore();
        (ConfigSession session, ConfigFormViewModel form) = Opened(store, new FakeDialogs());
        List<ConfigUiResult?> finished = RecordFinished(session);
        ChangeGreeting(form, "Hey");

        session.Save();

        Assert.That(store.Writes(), Is.EqualTo(new[] { SchemaName, ValuesName }));
        Assert.That(store.Peek(ValuesName), Does.Contain("\"greeting\":\"Hey\""));
        Assert.That(finished.Single()!.Status, Is.EqualTo(ConfigUiStatus.Saved));
        Assert.That(session.Outcome!.Message, Is.Null);
    }

    [Test]
    public void Save_ReplaceUnreadableValues_ShowsTheBackupAndKeepsTheWarnings()
    {
        const string unreadable = "not json";
        FakeVariableStore store = OurStore().With(ValuesName, unreadable);
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.Replace);
        (ConfigSession session, _) = Opened(store, dialogs);

        session.Save();

        Assert.That(dialogs.Backups, Is.EqualTo(new[] { ValuesName + " -> " + _backupName }));
        Assert.That(store.Peek(_backupName), Is.EqualTo(unreadable));
        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Saved));
        Assert.That(
            session.Outcome.Warnings.Select(warning => warning.Code),
            Does.Contain(ConfigWarningCode.UnreadableValues).And.Contain(ConfigWarningCode.BackupCreated),
            "the warnings of reading and of writing"
        );
    }

    [Test]
    public void Save_KeepForeignValues_WritesWithoutBackup()
    {
        FakeVariableStore store = ForeignStore();
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.KeepValues);
        (ConfigSession session, _) = Opened(store, dialogs);

        session.Save();

        Assert.That(dialogs.Backups, Is.Empty);
        Assert.That(store.Peek(ValuesName), Does.Contain("\"$author\":\"" + OwnerId + "\""));
        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Saved));
    }

    [Test]
    public void Save_ConflictAfterOpening_AsksOnceWithoutKeepAndOverwrites()
    {
        FakeVariableStore store = OurStore();
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.Replace);
        (ConfigSession session, ConfigFormViewModel form) = Opened(store, dialogs);
        ChangeGreeting(form, "Hey");
        store.With(ValuesName, ForeignValues());

        session.Save();

        ConflictView view = dialogs.Conflicts.Single();
        Assert.That(view.CanKeep, Is.False);
        Assert.That(view.Conflicts.Single().StoredAuthor, Is.EqualTo("bob.other"));
        Assert.That(store.Peek(_backupName), Is.EqualTo(ForeignValues()));
        Assert.That(store.Peek(ValuesName), Does.Contain("\"greeting\":\"Hey\""), "the input of the user stays");
        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Saved));
    }

    [Test]
    public void Save_ConflictAfterOpeningCancelled_StaysOpenAndWritesNothing()
    {
        FakeVariableStore store = OurStore();
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.Cancel);
        (ConfigSession session, _) = Opened(store, dialogs);
        store.With(ValuesName, ForeignValues());

        session.Save();

        Assert.That(session.IsFinished, Is.False);
        Assert.That(store.Writes(), Is.Empty);
        Assert.That(store.Peek(ValuesName), Is.EqualTo(ForeignValues()));
    }

    [Test]
    public void Save_WritingFails_ShowsTheErrorAndStaysOpen()
    {
        FakeVariableStore store = FailingStore();
        (ConfigSession session, ConfigFormViewModel form) = Opened(store, new FakeDialogs());

        session.Save();

        Assert.That(session.IsFinished, Is.False);
        FormNotice notice = form.Notices.First();
        Assert.That(notice.Severity, Is.EqualTo(NoticeSeverity.Error));
        Assert.That(notice.Text, Does.StartWith("Saving failed.").And.Contain("Details: "));
        Assert.That(
            notice.Text,
            Does.Not.Contain("Saving the values failed"),
            "the words of the library are in the frame"
        );
        Assert.That(store.Peek(SchemaName), Is.Null, "the schema was rolled back");
    }

    [Test]
    public void Save_FormatBecameTooNewAfterOpening_ShowsATranslatedReason()
    {
        FakeVariableStore store = OurStore();
        (ConfigSession session, ConfigFormViewModel form) = Opened(store, new FakeDialogs());
        store.With(ValuesName, Values("9.0.0", "anna.demo"));

        session.Save();

        Assert.That(session.IsFinished, Is.False);
        Assert.That(form.Notices.Last().Text, Does.Contain("The stored data needs a newer version of the library."));
    }

    [Test]
    public void Save_FailsTwice_ShowsTheErrorOnce()
    {
        FakeVariableStore store = FailingStore();
        (ConfigSession session, ConfigFormViewModel form) = Opened(store, new FakeDialogs());
        int before = form.Notices.Count;

        session.Save();
        session.Save();

        Assert.That(form.Notices, Has.Count.EqualTo(before + 1));
    }

    [Test]
    public void Save_RollbackFails_ShowsTheRollbackError()
    {
        FakeVariableStore store = FailingStore().FailUnset(SchemaName);
        (ConfigSession session, ConfigFormViewModel form) = Opened(store, new FakeDialogs());

        session.Save();

        Assert.That(
            form.Notices.Where(notice => notice.Severity == NoticeSeverity.Error).Select(notice => notice.Text),
            Has.Some.Contains(SchemaName)
        );
        session.RequestClose();
        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Failed));
        Assert.That(
            session.Outcome.Warnings.Select(warning => warning.Code),
            Does.Contain(ConfigWarningCode.RollbackFailed)
        );
    }

    [Test]
    public void Save_AgainAfterAFailure_EndsWithSaved()
    {
        FakeVariableStore store = FailingStore();
        (ConfigSession session, _) = Opened(store, new FakeDialogs());
        session.Save();
        store.AllowSet(ValuesName);

        session.Save();

        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Saved));
        Assert.That(session.Outcome.Message, Is.Null);
    }

    [Test]
    public void Save_WhileTheBackupShows_WritesOnlyOnce()
    {
        FakeVariableStore store = ForeignStore();
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.Replace);
        (ConfigSession session, _) = Opened(store, dialogs);
        dialogs.WhileOpen = () =>
        {
            session.Save();
            session.RequestClose();
        };
        List<ConfigUiResult?> finished = RecordFinished(session);

        session.Save();

        Assert.That(store.Writes().Count(name => name == ValuesName), Is.EqualTo(1));
        Assert.That(finished.Single()!.Status, Is.EqualTo(ConfigUiStatus.Saved));
    }

    [Test]
    public void Save_BackupDialogFails_StillEndsWithSaved()
    {
        FakeVariableStore store = ForeignStore();
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.Replace);
        (ConfigSession session, _) = Opened(store, dialogs);
        dialogs.WhileOpen = () => throw new InvalidOperationException("The dialog failed.");

        Assert.Throws<InvalidOperationException>(() => session.Save());

        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Saved), "the values are written");
    }

    [Test]
    public void Save_AfterTheEnd_DoesNothing()
    {
        var store = new FakeVariableStore();
        (ConfigSession session, _) = Opened(store, new FakeDialogs());
        session.Save();
        int writes = store.Writes().Count;

        session.Save();

        Assert.That(store.Writes(), Has.Count.EqualTo(writes));
    }
}
