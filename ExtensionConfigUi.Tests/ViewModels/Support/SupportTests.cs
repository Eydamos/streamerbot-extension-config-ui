using System;
using System.Collections.Generic;
using ExtensionConfigUi.ViewModels.Support;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.ViewModels.Support;

[TestFixture]
public class SupportTests
{
    private sealed class Sample : ObservableObject
    {
        private int _number;

        public int Number
        {
            get => _number;
            set => Set(ref _number, value);
        }

        public void RaiseMany() => Raise("A", "B");
    }

    [Test]
    public void Set_RaisesTheEventOnlyForADifferentValue()
    {
        var sample = new Sample();
        List<string> changes = ViewModelTestData.RecordChanges(sample);

        sample.Number = 5;
        sample.Number = 5;

        Assert.That(changes, Is.EqualTo(new List<string> { "Number" }));
    }

    [Test]
    public void Raise_CanReportSeveralProperties()
    {
        var sample = new Sample();
        List<string> changes = ViewModelTestData.RecordChanges(sample);

        sample.RaiseMany();

        Assert.That(changes, Is.EqualTo(new List<string> { "A", "B" }));
    }

    [Test]
    public void RelayCommand_RunsTheActionAndAsksTheCondition()
    {
        int calls = 0;
        bool allowed = false;
        var command = new RelayCommand(() => calls++, () => allowed);

        Assert.That(command.CanExecute(null), Is.False);
        allowed = true;
        Assert.That(command.CanExecute(null), Is.True);
        command.Execute(null);

        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public void RelayCommand_WithoutConditionCanAlwaysRun()
    {
        Assert.That(new RelayCommand(() => { }).CanExecute(null), Is.True);
    }

    [Test]
    public void RelayCommand_RaisesCanExecuteChangedOnRequest()
    {
        var command = new RelayCommand(() => { });
        int raised = 0;
        command.CanExecuteChanged += (_, _) => raised++;

        command.RaiseCanExecuteChanged();

        Assert.That(raised, Is.EqualTo(1));
    }

    [Test]
    public void RelayCommand_RejectsNoAction()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new RelayCommand(null!));
    }
}
