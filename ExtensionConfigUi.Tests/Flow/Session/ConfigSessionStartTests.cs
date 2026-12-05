using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Flow.Dialogs;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Flow.Session.SessionTestData;
using static ExtensionConfigUi.Tests.Storage.StorageTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.Flow.Session;

[TestFixture]
public class ConfigSessionStartTests
{
    private static string Greeting(ConfigFormViewModel form) => Field<TextFieldViewModel>(form, "greeting").Value;

    [Test]
    public void Prepare_ReadingFails_EndsWithFailedAndNeedsNoWindow()
    {
        ConfigSession session = NewSession(new FakeVariableStore().FailGet(ValuesName), new FakeDialogs());
        List<SessionOutcome?> finished = RecordFinished(session);

        session.Prepare();

        Assert.That(session.IsFinished, Is.True);
        Assert.That(session.Outcome!.Status, Is.EqualTo(SessionStatus.Failed));
        Assert.That(session.Outcome.Message, Does.StartWith("Reading the stored config failed"));
        Assert.That(finished, Has.Count.EqualTo(1));
        Assert.That(session.Start(), Is.Null);
    }

    [Test]
    public void Prepare_NewerFormat_EndsWithLibraryTooOldAndTheFormat()
    {
        FakeVariableStore store = new FakeVariableStore()
            .With(ValuesName, Values("2.1.0", OwnerId))
            .With(SchemaName, OurSchema());
        var dialogs = new FakeDialogs();
        ConfigSession session = NewSession(store, dialogs);

        session.Prepare();

        Assert.That(session.Outcome!.Status, Is.EqualTo(SessionStatus.LibraryTooOld));
        Assert.That(session.Outcome.RequiredVersion, Is.EqualTo("format 2.1.0"));
        Assert.That(session.Outcome.Message, Is.EqualTo(StorageMessages.LibraryTooOld));
        Assert.That(dialogs.Conflicts, Is.Empty);
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void Start_BeforePrepare_Throws()
    {
        ConfigSession session = NewSession(new FakeVariableStore(), new FakeDialogs());

        Assert.Throws<InvalidOperationException>(() => session.Start());
    }

    [Test]
    public void Start_NoConflict_ShowsTheStoredValuesWithoutDialog()
    {
        FakeVariableStore store = OurStore().With(ValuesName, Values("1.0.0", OwnerId));
        var dialogs = new FakeDialogs();

        (ConfigSession session, ConfigFormViewModel form) = Opened(store, dialogs);

        Assert.That(dialogs.Conflicts, Is.Empty);
        Assert.That(session.IsFinished, Is.False);
        Assert.That(Greeting(form), Is.EqualTo("Hi"));
        Assert.That(session.Start(), Is.SameAs(form), "a second start keeps the form");
    }

    [Test]
    public void Start_ForeignValues_AsksWithThreeAnswers()
    {
        FakeVariableStore store = ForeignStore();
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.Cancel);

        Opened(store, dialogs);

        ConflictView view = dialogs.Conflicts.Single();
        Assert.That(view.CanKeep, Is.True);
        Assert.That(view.Title, Is.EqualTo("Demo"));
        Assert.That(
            view.Conflicts.Select(conflict => (conflict.VariableName, conflict.StoredAuthor, conflict.NewAuthor)),
            Is.EqualTo(new[] { (ValuesName, (string?)"bob.other", OwnerId) })
        );
    }

    [Test]
    public void Start_UnreadableValues_AsksWithoutKeep()
    {
        FakeVariableStore store = OurStore().With(ValuesName, "not json");
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.Replace);

        (_, ConfigFormViewModel form) = Opened(store, dialogs);

        Assert.That(dialogs.Conflicts.Single().CanKeep, Is.False);
        Assert.That(dialogs.Conflicts.Single().Conflicts.Single().StoredAuthor, Is.Null);
        Assert.That(form.Notices, Is.Not.Empty, "the notice tells that saving backs up the content");
    }

    [Test]
    public void Start_KeepValues_ShowsTheStoredValues()
    {
        FakeVariableStore store = ForeignStore();

        (_, ConfigFormViewModel form) = Opened(store, new FakeDialogs().AnswerConflict(ConflictAnswer.KeepValues));

        Assert.That(Greeting(form), Is.EqualTo("Hi"));
        Assert.That(form.HasChangesSinceOpen, Is.False);
        Assert.That(
            form.Fields.All(field => field.DiffersFromStored),
            Is.True,
            "the stored values belong to someone else, so there is no baseline"
        );
    }

    [Test]
    public void Start_Replace_ShowsTheDefaults()
    {
        FakeVariableStore store = ForeignStore();

        (_, ConfigFormViewModel form) = Opened(store, new FakeDialogs().AnswerConflict(ConflictAnswer.Replace));

        Assert.That(Greeting(form), Is.EqualTo("Hello"));
    }

    [Test]
    public void Start_Cancel_EndsWithConflictAndWritesNothing()
    {
        FakeVariableStore store = ForeignStore();
        ConfigSession session = NewSession(store, new FakeDialogs().AnswerConflict(ConflictAnswer.Cancel));
        List<SessionOutcome?> finished = RecordFinished(session);
        session.Prepare();

        ConfigFormViewModel? form = session.Start();

        Assert.That(form, Is.Null);
        Assert.That(finished, Has.Count.EqualTo(1));
        Assert.That(session.Outcome!.Status, Is.EqualTo(SessionStatus.Conflict));
        Assert.That(session.Outcome.Message, Is.EqualTo(StorageMessages.Conflict));
        Assert.That(session.Outcome.Conflicts.Single().StoredAuthor, Is.EqualTo("bob.other"));
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void Start_KeepValuesNotOffered_CancelsLikeCancel()
    {
        FakeVariableStore store = OurStore().With(ValuesName, "not json");
        ConfigSession session = NewSession(store, new FakeDialogs().AnswerConflict(ConflictAnswer.KeepValues));
        session.Prepare();

        Assert.That(session.Start(), Is.Null);
        Assert.That(session.Outcome!.Status, Is.EqualTo(SessionStatus.Conflict));
    }

    [Test]
    public void Start_BeforeTheForm_SaveAndCloseDoNothing()
    {
        FakeVariableStore store = ForeignStore();
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.Replace);
        ConfigSession session = NewSession(store, dialogs);
        dialogs.WhileOpen = () =>
        {
            session.Save();
            session.RequestClose();
        };
        session.Prepare();

        session.Start();

        Assert.That(session.IsFinished, Is.False);
        Assert.That(store.Writes(), Is.Empty);
    }
}
