using System;
using System.Linq;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Storage.Writing;
using ExtensionConfigUi.ViewModels.Dialogs;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Dialogs;

[TestFixture]
public class ConflictDialogViewModelTests
{
    private static ConflictView View(bool canKeep) =>
        new(
            "Subathon Timer",
            new[]
            {
                new ConfigConflict("timer", "bob.other", "anna.timer"),
                new ConfigConflict("timer_schema", null, "anna.timer"),
            },
            canKeep
        );

    [Test]
    public void Texts_NameTheConfigTheOwnersAndTheWriter()
    {
        var model = new ConflictDialogViewModel(View(canKeep: true), English);

        Assert.That(model.Title, Is.EqualTo("Data of another extension"));
        Assert.That(model.Message, Does.Contain("\"Subathon Timer\""));
        Assert.That(
            model.Rows.Select(row => (row.VariableName, row.Owner)),
            Is.EqualTo(new[] { ("timer", "bob.other"), ("timer_schema", "unknown") })
        );
        Assert.That(model.WriterText, Is.EqualTo("This extension: anna.timer"));
        Assert.That(model.VariableHeader, Is.EqualTo("Variable"));
        Assert.That(model.OwnerHeader, Is.EqualTo("Owner"));
        Assert.That(model.CancelText, Is.EqualTo("Cancel"));
    }

    [Test]
    public void CanKeep_HasThreeAnswers()
    {
        var model = new ConflictDialogViewModel(View(canKeep: true), English);

        Assert.That(model.PrimaryText, Is.EqualTo("Keep values"));
        Assert.That(model.PrimaryAnswer, Is.EqualTo(ConflictAnswer.KeepValues));
        Assert.That(model.SecondaryText, Is.EqualTo("Start fresh"));
        Assert.That(model.Hints, Has.Count.EqualTo(2).And.Some.Contains("different meaning"));
    }

    [Test]
    public void CannotKeep_HasOverwriteAndCancel()
    {
        var model = new ConflictDialogViewModel(View(canKeep: false), English);

        Assert.That(model.PrimaryText, Is.EqualTo("Overwrite"));
        Assert.That(model.PrimaryAnswer, Is.EqualTo(ConflictAnswer.Replace));
        Assert.That(model.SecondaryText, Is.Null);
        Assert.That(model.Hints.Single(), Does.StartWith("Overwrite:"));
    }

    [Test]
    public void German_HasItsOwnTexts()
    {
        var model = new ConflictDialogViewModel(View(canKeep: true), German);

        Assert.That(model.Message, Does.Contain("„Subathon Timer“"));
        Assert.That(model.PrimaryText, Is.EqualTo("Werte behalten"));
        Assert.That(model.Rows[1].Owner, Is.EqualTo("unbekannt"));
    }

    [Test]
    public void Constructor_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new ConflictDialogViewModel(null!, English));
        Assert.Throws<ArgumentNullException>(() => _ = new ConflictDialogViewModel(View(true), null!));
    }
}
