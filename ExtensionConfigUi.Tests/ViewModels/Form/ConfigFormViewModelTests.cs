using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Fields.Numbers;
using ExtensionConfigUi.ViewModels.Form;
using ExtensionConfigUi.ViewModels.Notices;
using ExtensionConfigUi.ViewModels.Structure;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Form;

[TestFixture]
public class ConfigFormViewModelTests
{
    private static ConfigFormViewModel Load(
        ConfigDescription description,
        Action? onSave = null,
        Action? onCancel = null
    ) =>
        FormLoader.Load(
            description,
            new ExtensionConfigUi.Storage.ConfigStorage(new FakeVariableStore()).Read(description),
            StartValues.Stored,
            English,
            onSave ?? (() => { }),
            onCancel ?? (() => { })
        );

    private static ConfigDescription Build(Func<ConfigBuilder, ConfigBuilder> configure) =>
        configure(ConfigBuilder.Create("anna", "demo")).Build().Description;

    [Test]
    public void SaveAndCancel_RunTheActionsOfTheConstructor()
    {
        int saved = 0;
        int cancelled = 0;
        ConfigFormViewModel form = Load(
            Build(b => b.Text("a", f => f.Label("A").Default("x"))),
            () => saved++,
            () => cancelled++
        );

        form.SaveCommand.Execute(null);
        form.CancelCommand.Execute(null);
        form.CancelCommand.Execute(null);

        Assert.That(saved, Is.EqualTo(1));
        Assert.That(cancelled, Is.EqualTo(2));
    }

    [Test]
    public void TryBuildValues_GivesTheValuesOfTheFields()
    {
        ConfigDescription description = Build(b =>
            b.Text("greeting", f => f.Label("G").Default("Hello"))
                .Integer("count", f => f.Label("C").Default(3))
                .Bool("on", f => f.Label("O"))
        );
        ConfigFormViewModel form = Load(description);
        Field<TextFieldViewModel>(form, "greeting").Value = "  Hi  ";
        Field<NumberFieldViewModel>(form, "count").InputText = "7";

        Assert.That(form.TryBuildValues(out ConfigValues values), Is.True);

        Assert.That(values["greeting"], Is.EqualTo("Hi"));
        Assert.That(values["count"], Is.EqualTo(7L));
        Assert.That(values["on"], Is.EqualTo(false));
        Assert.That(values.Description, Is.SameAs(description));
    }

    [Test]
    public void TryBuildValues_FailsAndShowsTheFirstErrorIfAFieldIsNotValid()
    {
        ConfigDescription description = Build(b =>
            b.Page("p1", p => p.Title("P1").Text("a", f => f.Label("A").Default("x")))
                .Page("p2", p => p.Title("P2").Integer("n", f => f.Label("N").Min(0).Max(5).Default(1)))
        );
        ConfigFormViewModel form = Load(description);
        Field<NumberFieldViewModel>(form, "n").InputText = "99";

        Assert.That(form.TryBuildValues(out _), Is.False);

        Assert.That(form.SelectedPage!.Key, Is.EqualTo("p2"));
        Assert.That(Field<NumberFieldViewModel>(form, "n").Error, Is.Not.Null);
    }

    [Test]
    public void ValidateAll_TouchesEveryFieldAndReturnsTheFirstFieldWithAnError()
    {
        ConfigDescription description = Build(b =>
            b.Text("a", f => f.Label("A")).Text("b", f => f.Label("B")).Text("c", f => f.Label("C").Default("x"))
        );
        ConfigFormViewModel form = Load(description);

        FieldViewModel? first = form.ValidateAll();

        Assert.That(first!.Key, Is.EqualTo("a"));
        Assert.That(form.Fields.Select(field => field.IsTouched), Is.EqualTo(new List<bool> { true, true, true }));
        Assert.That(Field<TextFieldViewModel>(form, "b").Error, Is.Not.Null);
        Field<TextFieldViewModel>(form, "a").Value = "1";
        Field<TextFieldViewModel>(form, "b").Value = "2";
        Assert.That(form.ValidateAll(), Is.Null);
    }

    [Test]
    public void ValidateAll_OpensTheGroupOfTheFirstError()
    {
        ConfigDescription description = Build(b =>
            b.Group("g", g => g.Title("G").Text("a", f => f.Label("A")))
                .Group("h", g => g.Title("H").Text("b", f => f.Label("B")))
        );
        ConfigFormViewModel form = Load(description);

        form.ValidateAll();

        var groups = form.Roots.OfType<GroupViewModel>().ToList();
        Assert.That(groups[0].IsExpanded, Is.True);
        Assert.That(groups[1].IsExpanded, Is.False);
    }

    [Test]
    public void TryBuildValues_AFieldOfAGroupThatIsOffIsNotCheckedAndKeepsItsValue()
    {
        ConfigDescription description = Build(b =>
            b.Group("g", g =>
                g.Title("G").Switch("on").Text("t", f => f.Label("T")).Integer("n", f => f.Label("N").Min(0).Max(5))
            )
        );
        ConfigFormViewModel form = Load(description);
        Field<NumberFieldViewModel>(form, "n").InputText = "abc";

        Assert.That(form.TryBuildValues(out ConfigValues values), Is.True);

        Assert.That(values["t"], Is.Null);
        Assert.That(
            values["n"],
            Is.Null,
            "the invalid input is no value, the value from the start of the window is kept"
        );
        Assert.That(values["on"], Is.EqualTo(false));
    }

    [Test]
    public void TryBuildValues_AFieldOfAGroupThatIsOffDoesNotSaveAValueThatBreaksARule()
    {
        ConfigDescription description = Build(b =>
            b.Group("g", g =>
                g.Title("G")
                    .Switch("on")
                    .Text("t", f => f.Label("T").Default("x"))
                    .Integer("n", f => f.Label("N").Min(0).Max(5).Default(3))
            )
        );
        ConfigFormViewModel form = Load(description);
        Field<TextFieldViewModel>(form, "t").Value = "";
        Field<NumberFieldViewModel>(form, "n").InputText = "99";

        Assert.That(form.TryBuildValues(out ConfigValues values), Is.True);

        Assert.That(values["t"], Is.EqualTo("x"));
        Assert.That(values["n"], Is.EqualTo(3L));
    }

    [Test]
    public void SelectStartPage_OpensThePageOfAFieldWithAWarning()
    {
        ConfigDescription description = Build(b =>
            b.Page("p1", p => p.Title("P1").Text("a", f => f.Label("A").Default("x")))
                .Page("p2", p => p.Title("P2").Group("g", g => g.Title("G").Text("b", f => f.Label("B").Default("y"))))
        );
        ConfigFormViewModel form = Load(description);

        form.SelectStartPage(new List<string> { "b" });

        Assert.That(form.SelectedPage!.Key, Is.EqualTo("p2"));
        Assert.That(
            form.Roots.OfType<PageViewModel>().Last().Children.OfType<GroupViewModel>().Single().IsExpanded,
            Is.True
        );
        form.SelectStartPage(new List<string>());
        Assert.That(form.SelectedPage!.Key, Is.EqualTo("p1"));
    }

    [Test]
    public void SelectedPage_ReportsItsChange()
    {
        ConfigFormViewModel form = Load(
            Build(b => b.Page("p1", p => p.Title("P1").Text("a", f => f.Label("A").Default("x"))))
        );
        List<string> changes = RecordChanges(form);

        form.SelectedPage = null;

        Assert.That(changes, Is.EqualTo(new List<string> { "SelectedPage" }));
    }

    private static ConfigDescription Folders() =>
        Build(b =>
            b.Page("general", p => p.Title("General").Text("a", f => f.Label("A").Default("x")))
                .Page("platforms", p =>
                    p.Title("Platforms")
                        .Page("twitch", t => t.Title("Twitch").Text("b", f => f.Label("B").Default("y")))
                        .Page("youtube", y => y.Title("YouTube").Text("c", f => f.Label("C").Default("z")))
                )
        );

    private static PageViewModel Page(ConfigFormViewModel form, string key) =>
        Pages(form.Roots).Single(page => page.Key == key);

    private static IEnumerable<PageViewModel> Pages(IEnumerable<NodeViewModel> nodes) =>
        nodes.OfType<PageViewModel>().SelectMany(page => Pages(page.Children).Prepend(page));

    [Test]
    public void Pages_HoldOnlyThePagesForTheNavigation()
    {
        ConfigFormViewModel form = Load(Folders());
        ConfigFormViewModel flat = Load(Build(b => b.Text("a", f => f.Label("A").Default("x"))));

        Assert.That(form.Pages.Select(page => page.Key), Is.EqualTo(new List<string> { "general", "platforms" }));
        Assert.That(
            Page(form, "platforms").Pages.Select(page => page.Key),
            Is.EqualTo(new List<string> { "twitch", "youtube" })
        );
        Assert.That(Page(form, "general").Pages, Is.Empty);
        Assert.That(flat.Pages, Is.Empty);
        Assert.That(flat.HasPages, Is.False);
    }

    [Test]
    public void SelectedPage_MarksThePageAndOpensItsFolder()
    {
        ConfigFormViewModel form = Load(Folders());
        PageViewModel twitch = Page(form, "twitch");
        PageViewModel general = Page(form, "general");

        form.SelectedPage = twitch;

        Assert.That(twitch.IsSelected, Is.True);
        Assert.That(general.IsSelected, Is.False);
        Assert.That(Page(form, "platforms").IsExpanded, Is.True);
        form.SelectedPage = general;
        Assert.That(twitch.IsSelected, Is.False);
        Assert.That(general.IsSelected, Is.True);
        form.SelectedPage = null;
        Assert.That(general.IsSelected, Is.False);
    }

    [Test]
    public void SelectedPage_ASelectedFolderIsOpen()
    {
        ConfigFormViewModel form = Load(Folders());
        PageViewModel platforms = Page(form, "platforms");

        form.SelectedPage = platforms;

        Assert.That(platforms.IsSelected, Is.True);
        Assert.That(platforms.IsExpanded, Is.True);
    }

    [Test]
    public void SelectedPage_FollowsThePageThatTheNavigationOrACardSelects()
    {
        ConfigFormViewModel form = Load(Folders());
        PageViewModel youtube = Page(form, "youtube");
        PageViewModel general = Page(form, "general");

        youtube.IsSelected = true;
        Assert.That(form.SelectedPage, Is.SameAs(youtube));
        Assert.That(Page(form, "platforms").IsExpanded, Is.True);

        general.OpenCommand.Execute(null);
        Assert.That(form.SelectedPage, Is.SameAs(general));
        Assert.That(youtube.IsSelected, Is.False);

        general.IsSelected = false;
        Assert.That(form.SelectedPage, Is.SameAs(general), "a page that is no longer selected does not clear the form");
    }

    [Test]
    public void SelectedPage_APageThatIsNotInTheFormIsSelectedWithoutAFolder()
    {
        ConfigFormViewModel form = Load(Folders());
        var stranger = new PageViewModel(
            ExtensionConfigUi.Tests.Model.ModelTestData.Page("x"),
            English,
            new List<NodeViewModel>(),
            new PageSelection()
        );

        form.SelectedPage = stranger;

        Assert.That(form.SelectedPage, Is.SameAs(stranger));
    }

    [Test]
    public void Reveal_AFieldThatIsNotInTheFormChangesNothing()
    {
        ConfigFormViewModel form = Load(Build(b => b.Text("a", f => f.Label("A").Default("x"))));
        var stranger = new TextFieldViewModel(ExtensionConfigUi.Tests.Model.ModelTestData.TextField("z"), English);

        Assert.DoesNotThrow(() => form.Reveal(stranger));
        Assert.That(form.SelectedPage, Is.Null);
    }

    [Test]
    public void Notices_CanBeAddedByTheCaller()
    {
        ConfigFormViewModel form = Load(Build(b => b.Text("a", f => f.Label("A").Default("x"))));

        form.Notices.Add(new FormNotice(NoticeSeverity.Error, "Saving failed."));

        Assert.That(form.Notices.Single().Text, Is.EqualTo("Saving failed."));
    }

    [Test]
    public void AddNotices_PutsNewOnesOnTopAndErrorsBeforeWarnings()
    {
        ConfigFormViewModel form = Load(Build(b => b.Text("a", f => f.Label("A").Default("x"))));

        form.AddNotices(new[] { Notice(NoticeSeverity.Warning, "w1"), Notice(NoticeSeverity.Information, "i1") });
        form.AddNotices(new[] { Notice(NoticeSeverity.Warning, "w2"), Notice(NoticeSeverity.Error, "e1") });
        form.AddNotices(
            new[]
            {
                Notice(NoticeSeverity.Error, "e2"),
                Notice(NoticeSeverity.Warning, "w3"),
                Notice(NoticeSeverity.Warning, "w4"),
            }
        );

        Assert.That(form.Notices.Select(notice => notice.Text), Is.EqualTo("e2 e1 w3 w4 w2 w1 i1".Split(' ')));
    }

    private static FormNotice Notice(NoticeSeverity severity, string text) => new(severity, text);

    [Test]
    public void Constructor_RejectsNull()
    {
        ConfigDescription description = Build(b => b.Text("a", f => f.Label("A").Default("x")));
        var none = new List<NodeViewModel>();
        var noFields = new List<FieldViewModel>();
        var navigation = new FormNavigation(new PageSelection(), none);

        Assert.Throws<ArgumentNullException>(() =>
            _ = new ConfigFormViewModel(null!, English, none, noFields, () => { }, () => { }, navigation)
        );
        Assert.Throws<ArgumentNullException>(() =>
            _ = new ConfigFormViewModel(description, null!, none, noFields, () => { }, () => { }, navigation)
        );
        Assert.Throws<ArgumentNullException>(() =>
            _ = new ConfigFormViewModel(description, English, null!, noFields, () => { }, () => { }, navigation)
        );
        Assert.Throws<ArgumentNullException>(() =>
            _ = new ConfigFormViewModel(description, English, none, null!, () => { }, () => { }, navigation)
        );
        Assert.Throws<ArgumentNullException>(() =>
            _ = new ConfigFormViewModel(description, English, none, noFields, null!, () => { }, navigation)
        );
        Assert.Throws<ArgumentNullException>(() =>
            _ = new ConfigFormViewModel(description, English, none, noFields, () => { }, null!, navigation)
        );
        Assert.Throws<ArgumentNullException>(() =>
            _ = new ConfigFormViewModel(description, English, none, noFields, () => { }, () => { }, null!)
        );
    }
}
