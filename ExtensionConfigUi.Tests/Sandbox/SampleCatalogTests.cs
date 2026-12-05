using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Threading;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Sandbox.Samples;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Reading;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Ui.Windows.Support.WindowHarness;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.Sandbox;

/// <summary>The samples of the sandbox are the way to look at the window by eye, so every one of them has to work.</summary>
[TestFixture]
public class SampleCatalogTests
{
    private static IEnumerable<TestCaseData> Samples() =>
        SampleCatalog.All.Select(sample => new TestCaseData(sample.Name).SetArgDisplayNames(sample.Name));

    [Test]
    public void TheCatalog_HasSamplesWithDifferentNames()
    {
        Assert.That(SampleCatalog.All, Is.Not.Empty);
        Assert.That(
            SampleCatalog.All.Select(sample => sample.Name).Distinct().Count(),
            Is.EqualTo(SampleCatalog.All.Count)
        );
    }

    [TestCase("Conflict: values of another extension", true)]
    [TestCase("Conflict: values that cannot be read", false)]
    [TestCase("Conflict: JSON without an author", false)]
    public void EveryConflictSample_StoresDataOfSomeoneElse(string name, bool canKeep)
    {
        Sample sample = SampleCatalog.All.Single(candidate => candidate.Name == name);
        var store = new FakeVariableStore();
        sample.Stored(store);

        ReadResult read = new ConfigStorage(store).Read(sample.Build().Description);

        Assert.That(read.Owners!.HasConflict, Is.True);
        Assert.That(read.Owners.StoredValues is not null, Is.EqualTo(canKeep), "only values in our format can be kept");
    }

    [TestCaseSource(nameof(Samples))]
    public void EverySample_BuildsAndOpensInTheWindow(string name)
    {
        Sample sample = SampleCatalog.All.Single(candidate => candidate.Name == name);
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                SynchronizationContext.SetSynchronizationContext(
                    new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher)
                );
                ConfigDescription description = sample.Build().Description;
                ConfigFormViewModel form = FormLoader.Load(
                    description,
                    new ConfigStorage(new FakeVariableStore()).Read(description),
                    StartValues.Stored,
                    English,
                    () => { },
                    () => { }
                );
                ConfigWindow window = ShowWindow(form);
                Assert.That(form.TryBuildValues(out _), Is.True, "a sample starts with values that are valid");
                window.Close();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.That(thread.Join(TimeSpan.FromSeconds(60)), Is.True);
        Assert.That(failure, Is.Null, failure?.ToString());
    }
}
