using System;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Flow.Show;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Flow.Session.SessionTestData;
using static ExtensionConfigUi.Tests.Storage.StorageTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.Flow.Show;

[TestFixture]
public class ShowRunnerTests
{
    private static readonly SemanticVersion _installed = LibraryVersion.Parse("0.4.0");

    private static ConfigDescription Requiring(string version) =>
        ConfigBuilder
            .Create("anna", "demo")
            .Version("1.2.0")
            .RequireLibrary(version)
            .Text("greeting", f => f.Label("Greeting").Default("Hello"))
            .Build()
            .Description;

    private static ConfigUiResult Run(
        FakeVariableStore store,
        FakeScreen screen,
        ConfigDescription? description = null,
        UiLocalizer? localizer = null
    ) => ShowRunner.Run(description ?? Description, store, screen, localizer ?? English, _installed);

    [Test]
    public void Run_LibraryOlderThanRequired_TellsTheUserAndReadsNothing()
    {
        var store = new FakeVariableStore();
        var screen = new FakeScreen();

        ConfigUiResult result = Run(store, screen, Requiring("1.2.0"));

        Assert.That(screen.TooOld.Single(), Is.EqualTo("Installed version: 0.4.0 | Required version: 1.2.0"));
        Assert.That(screen.ShownWindows, Is.Zero);
        Assert.That(store.Log, Is.Empty, "the version comes before reading");
        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.LibraryTooOld));
        Assert.That(result.InstalledVersion, Is.EqualTo("0.4.0"));
        Assert.That(result.RequiredVersion, Is.EqualTo("1.2.0"));
        Assert.That(result.Message, Does.Contain("1.2.0").And.Contain("0.4.0"));
    }

    [Test]
    public void Run_LibraryAsNewAsRequired_OpensTheWindow()
    {
        var screen = new FakeScreen();

        ConfigUiResult result = Run(new FakeVariableStore(), screen, Requiring("0.4.0"));

        Assert.That(screen.ShownWindows, Is.EqualTo(1));
        Assert.That(screen.TooOld, Is.Empty);
        Assert.That(result.Status, Is.Not.EqualTo(ConfigUiStatus.LibraryTooOld));
    }

    [Test]
    public void Run_StoredFormatTooNew_TellsTheUserWithoutTheConfigWindow()
    {
        FakeVariableStore store = new FakeVariableStore()
            .With(ValuesName, Values("2.1.0", OwnerId))
            .With(SchemaName, OurSchema());
        var screen = new FakeScreen();

        ConfigUiResult result = Run(store, screen);

        Assert.That(screen.ShownWindows, Is.Zero);
        Assert.That(screen.TooOld.Single(), Is.EqualTo("Installed version: 0.4.0 | Required version: format 2.1.0"));
        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.LibraryTooOld));
        Assert.That(result.InstalledVersion, Is.EqualTo("0.4.0"));
        Assert.That(result.RequiredVersion, Is.EqualTo("format 2.1.0"));
        Assert.That(store.Writes(), Is.Empty);
    }

    [Test]
    public void Run_UserSaves_EndsWithSavedAndTheWarnings()
    {
        FakeVariableStore store = OurStore().With(ValuesName, "not json");
        var screen = new FakeScreen { WhileOpen = session => session.Save() };
        screen.FakeDialogs.AnswerConflict(ConflictAnswer.Replace);

        ConfigUiResult result = Run(store, screen);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Saved));
        Assert.That(result.IsSaved, Is.True);
        Assert.That(
            result.Warnings.Select(warning => warning.Code),
            Does.Contain(ConfigWarningCode.UnreadableValues).And.Contain(ConfigWarningCode.BackupCreated)
        );
        Assert.That(store.Writes(), Does.Contain(ValuesName));
    }

    [Test]
    public void Run_UserCloses_EndsWithCancelled()
    {
        var screen = new FakeScreen { WhileOpen = session => session.RequestClose() };

        ConfigUiResult result = Run(OurStore(), screen);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Cancelled));
    }

    [Test]
    public void Run_UserCancelsTheConflict_EndsWithConflictAndTheVariables()
    {
        var screen = new FakeScreen();
        screen.FakeDialogs.AnswerConflict(ConflictAnswer.Cancel);

        ConfigUiResult result = Run(ForeignStore(), screen);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Conflict));
        Assert.That(screen.Errors, Is.Empty, "the user chose to cancel, so there is no error to show");
        Assert.That(result.Conflicts.Single().Variable, Is.EqualTo(ValuesName));
        Assert.That(result.Conflicts.Single().StoredAuthor, Is.EqualTo("bob.other"));
    }

    [Test]
    public void Run_ReadingFails_EndsWithFailedAndShowsTheErrorInsteadOfTheForm()
    {
        var screen = new FakeScreen();

        ConfigUiResult result = Run(new FakeVariableStore().FailGet(ValuesName), screen);

        Assert.That(screen.ShownWindows, Is.Zero);
        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Failed));
        Assert.That(result.Message, Does.StartWith("Reading the stored config failed"));
        Assert.That(screen.Errors.Single(), Is.EqualTo("Details: " + result.Message));
    }

    [Test]
    public void Run_ReadingFailsAndTheErrorWindowFails_EndsWithFailedAndLogsTheErrors()
    {
        FakeVariableStore store = new FakeVariableStore().FailGet(ValuesName);
        var screen = new FakeScreen { FailOnError = new InvalidOperationException("No window.") };

        ConfigUiResult result = Run(store, screen);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Failed));
        Assert.That(result.Message, Does.StartWith("Reading the stored config failed"));
        Assert.That(store.Warnings.Last(), Does.EndWith("The config window failed: No window."));
    }

    [Test]
    public void Run_WindowFails_EndsWithFailedAndLogsOnce()
    {
        var store = new FakeVariableStore();
        var screen = new FakeScreen { FailOnShow = new InvalidOperationException("Wpf.Ui is missing.") };

        ConfigUiResult result = Run(store, screen, localizer: German);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Failed));
        Assert.That(result.Message, Is.EqualTo("The config window failed: Wpf.Ui is missing."));
        Assert.That(
            screen.Errors.Single(),
            Is.EqualTo("Details: Im Konfigurationsfenster ist ein Fehler aufgetreten: Wpf.Ui is missing.")
        );
        Assert.That(store.Warnings, Has.Count.EqualTo(1));
        Assert.That(store.Warnings[0], Does.EndWith(result.Message!));
    }

    [Test]
    public void Run_WindowFailsAfterSaving_StaysSavedAndLogsTheError()
    {
        var store = new FakeVariableStore();
        var screen = new FakeScreen
        {
            WhileOpen = session =>
            {
                session.Save();
                throw new InvalidOperationException("Closing failed.");
            },
        };

        ConfigUiResult result = Run(store, screen);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Saved));
        Assert.That(screen.Errors, Is.Empty, "a saved config needs no error window");
        Assert.That(store.Warnings.Single(), Does.EndWith("The config window failed: Closing failed."));
    }

    [Test]
    public void Run_WindowClosesWithoutAResult_EndsWithFailedAndLogsOnce()
    {
        var store = new FakeVariableStore();
        var screen = new FakeScreen();

        ConfigUiResult result = Run(store, screen, localizer: German);

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.Failed));
        Assert.That(result.Message, Is.EqualTo("The config window closed unexpectedly. Your changes were not saved."));
        Assert.That(
            screen.Errors.Single(),
            Is.EqualTo(
                "Details: Das Konfigurationsfenster wurde unerwartet geschlossen. Ihre Änderungen wurden nicht gespeichert."
            )
        );
        Assert.That(store.Warnings.Single(), Does.EndWith(result.Message!));
    }

    [Test]
    public void Run_TooOldMessageFails_StaysLibraryTooOldAndLogsTheError()
    {
        var store = new FakeVariableStore();
        var screen = new FakeScreen { FailOnTooOld = new InvalidOperationException("No window.") };

        ConfigUiResult result = Run(store, screen, Requiring("1.2.0"));

        Assert.That(result.Status, Is.EqualTo(ConfigUiStatus.LibraryTooOld));
        Assert.That(store.Warnings.Single(), Does.EndWith("The config window failed: No window."));
    }

    [Test]
    public void Run_WithoutAVersion_UsesTheInstalledLibrary()
    {
        var screen = new FakeScreen();

        ConfigUiResult result = ShowRunner.Run(Requiring("999.0.0"), new FakeVariableStore(), screen, English);

        Assert.That(result.InstalledVersion, Is.EqualTo(LibraryVersion.Installed.ToString()));
    }

    [Test]
    public void Run_WithoutAnArgument_Throws()
    {
        var store = new FakeVariableStore();
        var screen = new FakeScreen();

        Assert.Throws<ArgumentNullException>(() => ShowRunner.Run(null!, store, screen, English, _installed));
        Assert.Throws<ArgumentNullException>(() => ShowRunner.Run(Description, null!, screen, English, _installed));
        Assert.Throws<ArgumentNullException>(() => ShowRunner.Run(Description, store, null!, English, _installed));
        Assert.Throws<ArgumentNullException>(() => ShowRunner.Run(Description, store, screen, null!, _installed));
        Assert.Throws<ArgumentNullException>(() => ShowRunner.Run(Description, store, screen, English, null!));
    }
}
