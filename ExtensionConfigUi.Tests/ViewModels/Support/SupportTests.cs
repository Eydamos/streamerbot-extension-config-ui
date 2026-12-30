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
    public void RelayCommand_RunsTheActionAndCanAlwaysRun()
    {
        int calls = 0;
        var command = new RelayCommand(() => calls++);

        Assert.That(command.CanExecute(null), Is.True);
        command.Execute(null);

        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public void RelayCommand_RejectsNoAction()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new RelayCommand(null!));
    }
}
