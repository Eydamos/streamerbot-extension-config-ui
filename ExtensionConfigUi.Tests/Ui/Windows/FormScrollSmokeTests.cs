using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Builders.Containers;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Ui.Windows.Support.WindowHarness;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.Ui.Windows;

/// <summary>Where the form is scrolled to after the user saves with an error or changes the page.</summary>
[TestFixture]
[Apartment(ApartmentState.STA)]
public class FormScrollSmokeTests
{
    [TestCase(false)]
    [TestCase(true)]
    public void SavingWithAnError_ScrollsToTheField(bool inClosedGroup)
    {
        WithForm(inClosedGroup, (window, form, scroller) =>
        {
            FieldViewModel last = form.Fields.Single(field => field.Key == "last");

            form.ValidateAll();
            Pump(window, TimeSpan.FromSeconds(1));

            FrameworkElement shown = Descendants<FrameworkElement>(scroller)
                .First(element => element.DataContext == last);
            Point top = shown.TranslatePoint(new Point(), scroller);
            Assert.That(top.Y, Is.InRange(0, scroller.ViewportHeight - shown.ActualHeight));
        });
    }

    [Test]
    public void ChangingThePage_StartsAtTheTop()
    {
        WithForm(false, (window, form, scroller) =>
        {
            scroller.ScrollToBottom();
            window.UpdateLayout();
            Assert.That(scroller.VerticalOffset, Is.GreaterThan(0));

            form.SelectedPage = form.Pages[1];
            window.UpdateLayout();

            Assert.That(scroller.VerticalOffset, Is.Zero);
        });
    }

    private static void WithForm(bool inClosedGroup, Action<ConfigWindow, ConfigFormViewModel, ScrollViewer> test)
    {
        ConfigDescription description = ConfigBuilder
            .Create("anna", "scroll")
            .Page("first", page =>
            {
                Fill(page.Title("First"), "a");
                if (inClosedGroup)
                {
                    page.Group("box", g => g.Title("Box").Text("last", f => f.Label("Last")));
                }
                else
                {
                    page.Text("last", f => f.Label("Last"));
                }
            })
            .Page("second", page => Fill(page.Title("Second"), "b"))
            .Build()
            .Description;
        OnWindowThread(() =>
        {
            ConfigFormViewModel form = FormLoader.Load(
                description,
                new ConfigStorage(new FakeVariableStore()).Read(description),
                StartValues.Defaults,
                English,
                () => { },
                () => { }
            );
            var window = new ConfigWindow(form, dark: null);
            window.Show();
            form.SelectedPage = form.Pages[0];
            Pump(window, TimeSpan.FromMilliseconds(200));
            ScrollViewer scroller = Descendants<ScrollViewer>(window)
                .Single(viewer => viewer.Content is ContentControl content && content.Style is not null);
            test(window, form, scroller);
            window.Close();
        });
    }

    private static PageBuilder Fill(PageBuilder page, string prefix)
    {
        for (int index = 0; index < 20; index++)
        {
            string key = prefix + index;
            page.Text(key, f => f.Label(key).Default("x"));
        }

        return page;
    }
}
