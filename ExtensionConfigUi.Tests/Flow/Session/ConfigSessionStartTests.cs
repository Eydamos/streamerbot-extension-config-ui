using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Flow.Dialogs;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Text.Ui;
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
    public void TryOpen_ReadingFails_EndsWithFailedAndNeedsNoWindow()
    {
        ConfigUiResult ended = Ended(new FakeVariableStore().FailGet(ValuesName));

        Assert.That(ended.Status, Is.EqualTo(ConfigUiStatus.Failed));
        Assert.That(ended.Message, Does.StartWith("Reading the stored config failed"));
        Assert.That(
            EndedWithMessage(new FakeVariableStore().FailGet(ValuesName), localizer: German).Message.Details,
            Does.StartWith("Details: Die gespeicherte Konfiguration konnte nicht gelesen werden: ")
        );
    }

    [Test]
    public void TryOpen_NewerFormat_EndsWithLibraryTooOldAndTheFormat()
    {
        FakeVariableStore store = new FakeVariableStore()
            .With(ValuesName, Values("2.1.0", OwnerId))
            .With(SchemaName, OurSchema());

        ConfigUiResult ended = Ended(store);

        Assert.That(ended.Status, Is.EqualTo(ConfigUiStatus.LibraryTooOld));
        Assert.That(ended.RequiredVersion, Is.EqualTo("format 2.1.0"));
        Assert.That(
            EndedWithMessage(store, localizer: German).Message.Lines[1],
            Is.EqualTo("Benötigte Version: Datenformat 2.1.0")
        );
        Assert.That(ended.Message, Is.EqualTo("The stored data needs a newer version of the library."));
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void TryOpen_LibraryOlderThanRequired_EndsWithBothVersionsBeforeReading()
    {
        var store = new FakeVariableStore();
        ConfigDescription description = ConfigBuilder
            .Create("anna", "demo")
            .RequireLibrary("1.2.0")
            .Text("greeting", f => f.Label("Greeting"))
            .Build()
            .Description;

        ConfigUiResult ended = Ended(store, description, LibraryVersion.Parse("0.4.0"));

        Assert.That(ended.Status, Is.EqualTo(ConfigUiStatus.LibraryTooOld));
        Assert.That(ended.InstalledVersion, Is.EqualTo("0.4.0"));
        Assert.That(ended.RequiredVersion, Is.EqualTo("1.2.0"));
        Assert.That(
            ended.Message,
            Is.EqualTo("The config needs version 1.2.0 of the library, but version 0.4.0 is installed.")
        );
        Assert.That(store.Log, Is.Empty, "nothing is read");
    }

    [Test]
    public void TryOpen_NewerFormat_NamesTheInstalledLibrary()
    {
        FakeVariableStore store = new FakeVariableStore()
            .With(ValuesName, Values("2.1.0", OwnerId))
            .With(SchemaName, OurSchema());

        Assert.That(Ended(store).InstalledVersion, Is.EqualTo(LibraryVersion.Installed.ToString()));
    }

    [Test]
    public void TryOpen_WithoutTheInstalledVersion_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _ = ConfigSession.TryOpen(
                Description,
                new ConfigStorage(new FakeVariableStore()),
                English,
                null!,
                out _,
                out _
            )
        );
    }

    [Test]
    public void Start_WithoutDialogs_Throws()
    {
        ConfigSession session = NewSession(OurStore());

        Assert.Throws<ArgumentNullException>(() => session.Start(null!));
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
        Assert.That(session.Start(dialogs), Is.SameAs(form), "a second start keeps the form");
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
            view.Conflicts.Select(conflict => (conflict.Variable, conflict.StoredAuthor, conflict.NewAuthor)),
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
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.Cancel);
        ConfigSession session = NewSession(store);
        List<ConfigUiResult?> finished = RecordFinished(session);

        ConfigFormViewModel? form = session.Start(dialogs);

        Assert.That(form, Is.Null);
        Assert.That(finished, Has.Count.EqualTo(1));
        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Conflict));
        Assert.That(session.Outcome.Message, Is.EqualTo(StorageMessages.Conflict));
        Assert.That(session.Outcome.Conflicts.Single().StoredAuthor, Is.EqualTo("bob.other"));
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void Start_KeepValuesNotOffered_CancelsLikeCancel()
    {
        FakeVariableStore store = OurStore().With(ValuesName, "not json");
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.KeepValues);
        ConfigSession session = NewSession(store);

        Assert.That(session.Start(dialogs), Is.Null);
        Assert.That(session.Outcome!.Status, Is.EqualTo(ConfigUiStatus.Conflict));
    }

    [Test]
    public void Start_BeforeTheForm_SaveAndCloseDoNothing()
    {
        FakeVariableStore store = ForeignStore();
        FakeDialogs dialogs = new FakeDialogs().AnswerConflict(ConflictAnswer.Replace);
        ConfigSession session = NewSession(store);
        dialogs.WhileOpen = () =>
        {
            session.Save();
            session.RequestClose();
        };

        session.Start(dialogs);

        Assert.That(session.IsFinished, Is.False);
        Assert.That(store.Writes(), Is.Empty);
    }
}
