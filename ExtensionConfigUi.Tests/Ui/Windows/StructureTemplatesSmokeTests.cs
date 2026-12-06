using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Form;
using ExtensionConfigUi.ViewModels.Structure;
using NUnit.Framework;
using Wpf.Ui.Controls;
using static ExtensionConfigUi.Tests.Ui.Windows.Support.WindowHarness;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;
using TextBlock = System.Windows.Controls.TextBlock;
using TreeViewItem = System.Windows.Controls.TreeViewItem;

namespace ExtensionConfigUi.Tests.Ui.Windows;

/// <summary>
/// Opens the window with pages, a folder and groups, and looks at the navigation, the page that is shown and the groups.
/// </summary>
[TestFixture]
public class StructureTemplatesSmokeTests
{
    private static ConfigDescription PagesAndGroups() =>
        ConfigBuilder
            .Create("anna", "structure")
            .Page("general", p =>
                p.Title("General")
                    .Icon("Settings")
                    .Text("channel", f => f.Label("Channel").Default("anna"))
                    .Group("sounds", g =>
                        g.Title("Sounds").Help("Which sounds play.").Bool("follow", f => f.Label("Play on follow"))
                    )
                    .Group("emotes", g =>
                        g.Title("Emotes").Expanded().Switch("emotes_on").Bool("bttv", f => f.Label("BetterTTV"))
                    )
            )
            .Page("platforms", p =>
                p.Title("Platforms")
                    .Icon("NoSuchSymbol")
                    .Page("twitch", t =>
                        t.Title("Twitch").Subtitle("Chat").Text("bot", f => f.Label("Bot name").Default("bot"))
                    )
                    .Page("youtube", y => y.Title("YouTube").Text("key", f => f.Label("Key").Default("k")))
            )
            .Build()
            .Description;

    private static (ConfigWindow Window, ConfigFormViewModel Form, List<string> Errors) Open(
        ConfigDescription description,
        FakeVariableStore? store = null
    )
    {
        List<string> errors = ListenForBindingErrors();
        ConfigFormViewModel form = FormLoader.Load(
            description,
            new ConfigStorage(store ?? new FakeVariableStore()).Read(description),
            StartValues.Stored,
            English,
            () => { },
            () => { }
        );
        var window = new ConfigWindow(form, dark: null);
        window.Show();
        window.UpdateLayout();
        return (window, form, errors);
    }

    // All texts that are built, also the ones that an animation has not shown yet. A part that is not built has no texts.
    private static string[] Texts(DependencyObject root) =>
        Descendants<TextBlock>(root).Select(block => block.Text).ToArray();

    private static PageViewModel Page(ConfigFormViewModel form, string key) =>
        form.Pages.SelectMany(page => page.Pages.Prepend(page)).Single(page => page.Key == key);

    [Test]
    public void TheNavigation_ShowsThePagesAndTheSelectedPageIsShownBesideIt()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, List<string> errors) = Open(PagesAndGroups());
            TreeView navigation = Descendants<TreeView>(window).Single();

            Assert.That(navigation.IsVisible, Is.True);
            Assert.That(navigation.Items.Count, Is.EqualTo(2));
            Assert.That(form.SelectedPage!.Key, Is.EqualTo("general"), "the first page with fields");
            var selected = (TreeViewItem)navigation.ItemContainerGenerator.ContainerFromItem(form.SelectedPage);
            Assert.That(selected.IsSelected, Is.True);
            string[] texts = Texts(window);
            Assert.That(texts, Does.Contain("Channel").And.Contain("Sounds").And.Contain("Platforms"));
            Assert.That(texts, Does.Not.Contain("Bot name"), "a page is built only when it is selected");
            Assert.That(texts.Where(text => text.Contains("ExtensionConfigUi.ViewModels")), Is.Empty);
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));
            window.Close();
        });
    }

    [Test]
    public void AFolder_ShowsACardForEachPage_AndACardOpensItsPage()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, List<string> errors) = Open(PagesAndGroups());

            form.SelectedPage = Page(form, "platforms");
            window.UpdateLayout();

            CardControl[] cards = Descendants<CardControl>(window).ToArray();
            Assert.That(cards, Has.Length.EqualTo(2));
            Assert.That(Texts(window), Does.Contain("Twitch").And.Contain("Chat").And.Contain("YouTube"));
            cards[0].Command.Execute(null);
            window.UpdateLayout();
            Assert.That(form.SelectedPage!.Key, Is.EqualTo("twitch"));
            Assert.That(Texts(window), Does.Contain("Bot name"));
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));
            window.Close();
        });
    }

    [Test]
    public void SelectingAPageInTheNavigation_ShowsIt()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, _) = Open(PagesAndGroups());
            TreeView navigation = Descendants<TreeView>(window).Single();

            var platforms = (TreeViewItem)navigation.ItemContainerGenerator.ContainerFromItem(Page(form, "platforms"));
            platforms.IsSelected = true;
            window.UpdateLayout();

            Assert.That(form.SelectedPage!.Key, Is.EqualTo("platforms"));
            Assert.That(platforms.IsExpanded, Is.True, "a selected folder shows its pages");
            var youtube = (TreeViewItem)platforms.ItemContainerGenerator.ContainerFromItem(Page(form, "youtube"));
            youtube.IsSelected = true;
            window.UpdateLayout();
            Assert.That(form.SelectedPage!.Key, Is.EqualTo("youtube"));
            Assert.That(platforms.IsSelected, Is.False);
            window.Close();
        });
    }

    [Test]
    public void AClosedGroup_BuildsItsFieldsWhenItOpens_AndItsSwitchTurnsTheFieldsOff()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, List<string> errors) = Open(PagesAndGroups());
            GroupViewModel sounds = form.Pages[0].Children.OfType<GroupViewModel>().First();
            GroupViewModel emotes = form.Pages[0].Children.OfType<GroupViewModel>().Last();

            Assert.That(Texts(window), Does.Not.Contain("Play on follow"), "a closed group has no fields yet");
            Assert.That(Texts(window), Does.Contain("BetterTTV"), "an open group shows its fields");
            sounds.IsExpanded = true;
            Pump(window, TimeSpan.FromMilliseconds(500));
            Assert.That(Texts(window), Does.Contain("Play on follow"));

            Assert.That(
                Descendants<ToggleSwitch>(window).Count(toggle => toggle.IsVisible),
                Is.EqualTo(3),
                "the switch of one group and two fields, the other group has no switch"
            );
            FieldViewModel bttv = form.Fields.Single(field => field.Key == "bttv");
            Assert.That(bttv.IsActive, Is.False, "the switch of the group is off");
            ((BoolFieldViewModel)emotes.Switch!).Value = true;
            Assert.That(bttv.IsActive, Is.True);
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));
            window.Close();
        });
    }

    [Test]
    public void AMissingHelpSubtitleOrSymbol_LeavesNoEmptySpace()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, List<string> errors) = Open(PagesAndGroups());
            TextBlock[] help = Descendants<TextBlock>(window).Where(HidesIfEmpty).ToArray();
            Assert.That(help.Select(block => block.Text), Does.Contain("Which sounds play.").And.Contain(""));
            Assert.That(help.Where(block => block.Text.Length == 0).All(block => !block.IsVisible), Is.True);

            form.SelectedPage = Page(form, "platforms");
            Pump(window, TimeSpan.FromMilliseconds(500));
            CardControl twitch = Card(window, "Twitch");
            CardControl youtube = Card(window, "YouTube");
            Assert.That(Descendants<TextBlock>(twitch).Any(block => block.Text == "Chat" && block.IsVisible), Is.True);
            Assert.That(
                Descendants<TextBlock>(youtube).Where(HidesIfEmpty).All(block => !block.IsVisible),
                Is.True,
                "YouTube has no subtitle"
            );
            Assert.That(
                Descendants<SymbolIcon>(youtube).Where(HidesIfEmpty).All(icon => !icon.IsVisible),
                Is.True,
                "YouTube has no symbol"
            );
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));
            window.Close();
        });
    }

    [Test]
    public void WithoutPages_ThereIsNoNavigation_AndTheFieldsAreShown()
    {
        OnWindowThread(() =>
        {
            ConfigDescription description = ConfigBuilder
                .Create("anna", "flat")
                .Text("name", f => f.Label("Name").Default("x"))
                .Group("more", g => g.Title("More").Expanded().Bool("on", f => f.Label("On")))
                .Build()
                .Description;
            (ConfigWindow window, _, List<string> errors) = Open(description);

            Assert.That(Descendants<TreeView>(window).Single().IsVisible, Is.False);
            Assert.That(Texts(window), Does.Contain("Name").And.Contain("More").And.Contain("On"));
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));
            window.Close();
        });
    }

    [Test]
    public void AFieldThatIsNotStoredYet_HasTheBadgeNew_AndSoHaveItsPageAndFolder()
    {
        OnWindowThread(() =>
        {
            var store = new FakeVariableStore();
            ConfigDescription stored = ConfigBuilder
                .Create("anna", "structure")
                .Page("general", p => p.Title("General").Text("channel", f => f.Label("Channel").Default("anna")))
                .Build()
                .Description;
            new ConfigStorage(store).Write(
                stored,
                ExtensionConfigUi.Json.Values.ConfigValues.Defaults(stored),
                ExtensionConfigUi.Storage.Writing.ConflictResolution.None
            );
            ConfigDescription later = ConfigBuilder
                .Create("anna", "structure")
                .Page("general", p =>
                    p.Title("General")
                        .Text("channel", f => f.Label("Channel").Default("anna"))
                        .Bool("greet", f => f.Label("Greet"))
                )
                .Page("platforms", p =>
                    p.Title("Platforms")
                        .Page("twitch", t => t.Title("Twitch").Text("bot", f => f.Label("Bot").Default("b")))
                )
                .Build()
                .Description;

            (ConfigWindow window, ConfigFormViewModel form, List<string> errors) = Open(later, store);

            Assert.That(form.SelectedPage!.Key, Is.EqualTo("general"));
            Assert.That(
                Descendants<TextBlock>(window).Count(block => block.Text == "New" && block.IsVisible),
                Is.EqualTo(3),
                "the field Greet, and in the navigation the page General and the folder Platforms"
            );
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));
            window.Close();
        });
    }

    [Test]
    public void TheNavigationTheCardsAndTheGroups_HaveNamesForScreenReaders()
    {
        OnWindowThread(() =>
        {
            (ConfigWindow window, ConfigFormViewModel form, _) = Open(PagesAndGroups());
            form.Pages[0].Children.OfType<GroupViewModel>().First().IsExpanded = true;
            Pump(window, TimeSpan.FromMilliseconds(500));

            Assert.That(NamelessInputs(window), Is.Empty, "a page with groups");
            form.SelectedPage = Page(form, "platforms");
            window.UpdateLayout();
            Assert.That(NamelessInputs(window), Is.Empty, "a folder with cards");
            window.Close();
        });
    }

    private static CardControl Card(DependencyObject root, string title) =>
        Descendants<CardControl>(root).Single(card => Descendants<TextBlock>(card).Any(block => block.Text == title));
}
