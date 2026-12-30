using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Schema;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Reading;
using ExtensionConfigUi.Tests.Json;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Form;
using ExtensionConfigUi.ViewModels.Notices;
using ExtensionConfigUi.ViewModels.Structure;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Form;

[TestFixture]
public class FormLoaderTests
{
    private static readonly ConfigDescription _description = ValuesTestData.Description;

    private static ReadResult Read(FakeVariableStore store, ConfigDescription? description = null) =>
        new ConfigStorage(store).Read(description ?? _description);

    private static ConfigFormViewModel Load(
        FakeVariableStore store,
        StartValues start = StartValues.Stored,
        UiLocalizer? localizer = null,
        ConfigDescription? description = null
    ) =>
        FormLoader.Load(
            description ?? _description,
            Read(store, description),
            start,
            localizer ?? English,
            () => { },
            () => { }
        );

    private static FakeVariableStore Stored(string fields, string version = "1.2.0")
    {
        string values =
            "{\"$format\":\"1.0.0\",\"$version\":\"" + version + "\",\"$author\":\"anna.demo\"," + fields + "}";
        return new FakeVariableStore().With("demo", values).With("demo_schema", StorageTestData.OurSchema());
    }

    private static object? ValueOf(ConfigFormViewModel form, string key)
    {
        Field<FieldViewModel>(form, key).TryGetValue(out object? value);
        return value;
    }

    [Test]
    public void FirstStart_ShowsTheDefaultsWithoutMarksOrMessages()
    {
        ConfigFormViewModel form = Load(new FakeVariableStore());

        Assert.That(ValueOf(form, "greeting"), Is.EqualTo("Hello"));
        Assert.That(ValueOf(form, "count"), Is.EqualTo(4L));
        Assert.That(form.Notices, Is.Empty);
        Assert.That(form.HasChangesSinceOpen, Is.False);
        Assert.That(
            form.Fields.All(field => field.DiffersFromStored),
            Is.True,
            "nothing is stored, so everything differs"
        );
        Assert.That(form.Fields.Any(field => field.HasChanged || field.HasNew || field.HasError), Is.False);
        Assert.That(form.HasPages, Is.False);
        Assert.That(form.Title, Is.EqualTo("Demo"));
    }

    [Test]
    public void StoredValues_AreShownAndNothingDiffersFromThem()
    {
        ConfigFormViewModel form = Load(Stored("\"greeting\":\"Hi\",\"count\":6"));

        Assert.That(ValueOf(form, "greeting"), Is.EqualTo("Hi"));
        Assert.That(ValueOf(form, "count"), Is.EqualTo(6L));
        Assert.That(form.HasChangesSinceOpen, Is.False);
        Assert.That(Field<FieldViewModel>(form, "greeting").DiffersFromStored, Is.False);
    }

    [Test]
    public void StoredValues_ChangingAFieldMarksItAndTheFormUntilItIsChangedBack()
    {
        ConfigFormViewModel form = Load(Stored("\"greeting\":\"Hi\""));
        var greeting = (TextFieldViewModel)Field<FieldViewModel>(form, "greeting");
        List<string> changes = RecordChanges(form);

        greeting.Value = "Hello again";

        Assert.That(form.HasChangesSinceOpen, Is.True);
        Assert.That(greeting.DiffersFromStored, Is.True);
        Assert.That(greeting.HasChanged, Is.True);
        Assert.That(changes, Does.Contain("HasChangesSinceOpen"));
        greeting.Value = "Hi";
        Assert.That(form.HasChangesSinceOpen, Is.False);
        Assert.That(greeting.HasChanged, Is.False);
    }

    [Test]
    public void StoredValues_AFieldThatIsMissingInTheStoredValuesIsNew()
    {
        ConfigFormViewModel form = Load(Stored("\"greeting\":\"Hi\""));

        Assert.That(Field<FieldViewModel>(form, "count").HasNew, Is.True);
        Assert.That(Field<FieldViewModel>(form, "count").HasNew, Is.True);
        Assert.That(Field<FieldViewModel>(form, "greeting").HasNew, Is.False);
    }

    [Test]
    public void StoredValues_AValueThatBreaksARuleShowsItsErrorAtOnce()
    {
        ConfigFormViewModel form = Load(Stored("\"greeting\":\"Hi\",\"count\":5"));

        Assert.That(ValueOf(form, "count"), Is.EqualTo(5L));
        Assert.That(Field<FieldViewModel>(form, "count").Error, Is.Not.Null);
        Assert.That(Field<FieldViewModel>(form, "count").HasError, Is.True);
        Assert.That(form.Notices.Single().FieldKey, Is.EqualTo("count"));
        Assert.That(form.Notices.Single().Severity, Is.EqualTo(NoticeSeverity.Warning));
    }

    [Test]
    public void StoredValues_AValueThatWasReplacedByTheDefaultCountsAsChanged()
    {
        ConfigFormViewModel form = Load(Stored("\"greeting\":\"Hi\",\"count\":\"abc\""));

        Assert.That(ValueOf(form, "count"), Is.EqualTo(4L));
        Assert.That(Field<FieldViewModel>(form, "count").DiffersFromStored, Is.True);
        Assert.That(Field<FieldViewModel>(form, "count").Error, Is.Null);
        Assert.That(form.Notices.Single().Text, Does.Contain("\"Count\""));
    }

    [Test]
    public void StoredValues_AnEmptyRequiredFieldShowsNoErrorUntilTheUserLeavesIt()
    {
        ConfigDescription description = ModelDescription();
        var store = new FakeVariableStore();

        ConfigFormViewModel form = Load(store, description: description);

        Assert.That(Field<FieldViewModel>(form, "t").Error, Is.Null);
        Assert.That(Field<FieldViewModel>(form, "t").HasError, Is.False);
        Assert.That(Field<FieldViewModel>(form, "t").Validate(), Is.Not.Null);
    }

    [Test]
    public void UnreadableValues_ShowTheDefaultsAndAWarningWithTheBackup()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", "not json at all");

        ConfigFormViewModel form = Load(store);

        Assert.That(ValueOf(form, "greeting"), Is.EqualTo("Hello"));
        Assert.That(form.Notices.Single().Text, Does.Contain("demo_backup"));
        Assert.That(form.Fields.Any(field => field.HasChanged), Is.False);
    }

    [Test]
    public void ForeignValues_StartWithTheStoredValuesOrTheDefaultsAsTheUserChose()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo", StorageTestData.Values("1.0.0", "bob.other"));

        ConfigFormViewModel kept = Load(store, StartValues.Stored);
        ConfigFormViewModel fresh = Load(store, StartValues.Defaults);

        Assert.That(ValueOf(kept, "greeting"), Is.EqualTo("Hi"));
        Assert.That(ValueOf(fresh, "greeting"), Is.EqualTo("Hello"));
        Assert.That(
            kept.Fields.Any(field => field.HasChanged || field.HasNew),
            Is.False,
            "foreign values are no baseline"
        );
        Assert.That(kept.Fields.All(field => field.DiffersFromStored), Is.True);
    }

    [Test]
    public void ForeignValuesThatAreKept_ShowWhatWasReplacedWhileReadingThem()
    {
        FakeVariableStore store = new FakeVariableStore().With(
            "demo",
            "{\"$format\":\"1.0.0\",\"$version\":\"9.0.0\",\"$author\":\"bob.other\",\"count\":\"abc\"}"
        );

        ConfigFormViewModel kept = Load(store, StartValues.Stored);
        ConfigFormViewModel fresh = Load(store, StartValues.Defaults);

        Assert.That(kept.Notices.Select(notice => notice.FieldKey), Does.Contain("count"));
        Assert.That(kept.Notices.Any(notice => notice.Text.Contains("9.0.0")), Is.True, "newer version");
        Assert.That(fresh.Notices, Is.Empty);
    }

    [Test]
    public void DefaultsChosen_ShowNoMessagesAboutStoredValues()
    {
        FakeVariableStore store = Stored("\"greeting\":\"Hi\",\"count\":\"abc\"")
            .With("demo_schema", "{\"$format\":\"1.0.0\",\"$version\":\"1.2.0\",\"$author\":\"bob.other\"}");

        ConfigFormViewModel form = Load(store, StartValues.Defaults);

        Assert.That(form.Notices, Is.Empty);
    }

    [Test]
    public void DefaultsChosenForOurValuesStartWithTheDefaults()
    {
        ConfigFormViewModel form = Load(Stored("\"greeting\":\"Hi\""), StartValues.Defaults);

        Assert.That(ValueOf(form, "greeting"), Is.EqualTo("Hello"));
        Assert.That(Field<FieldViewModel>(form, "greeting").DiffersFromStored, Is.True);
    }

    [Test]
    public void Version_AnOlderStoredVersionShowsANote()
    {
        ConfigFormViewModel updated = Load(Stored("\"greeting\":\"Hi\"", "1.1.0"));
        ConfigFormViewModel major = Load(Stored("\"greeting\":\"Hi\"", "0.9.0"));

        Assert.That(updated.Notices.Any(notice => notice.Severity == NoticeSeverity.Information), Is.True);
        Assert.That(
            major.Notices.Any(notice => notice.Severity == NoticeSeverity.Warning && notice.Text.Contains("1.2.0")),
            Is.True
        );
        Assert.That(Load(Stored("\"greeting\":\"Hi\"")).Notices, Is.Empty);
    }

    [Test]
    public void Group_ASwitchThatIsOffTurnsTheFieldsOfTheGroupOff()
    {
        ConfigFormViewModel off = Load(Stored("\"g_on\":false"));
        ConfigFormViewModel on = Load(Stored("\"g_on\":true"));

        Assert.That(Field<FieldViewModel>(off, "g_text").IsActive, Is.False);
        Assert.That(Field<FieldViewModel>(on, "g_text").IsActive, Is.True);
        Assert.That(off.Roots.OfType<GroupViewModel>().Single().Fields.Single().Key, Is.EqualTo("g_text"));
    }

    [Test]
    public void Pages_TheFirstPageThatHoldsFieldsIsSelected()
    {
        ConfigDescription description = PagesDescription();

        ConfigFormViewModel form = Load(new FakeVariableStore(), description: description);

        Assert.That(form.HasPages, Is.True);
        Assert.That(form.SelectedPage!.Key, Is.EqualTo("first"));
    }

    [Test]
    public void Pages_AFolderIsNotSelectedItsFirstPageIs()
    {
        ConfigDescription description = ConfigBuilder
            .Create("anna", "demo")
            .Page("folder", p =>
                p.Title("Folder").Page("inner", i => i.Title("Inner").Text("a", f => f.Label("A").Default("x")))
            )
            .Build()
            .Description;

        ConfigFormViewModel form = Load(new FakeVariableStore(), description: description);

        Assert.That(form.SelectedPage!.Key, Is.EqualTo("inner"));
    }

    [Test]
    public void Pages_AnErrorInTheStoredValuesOpensItsPageAndItsGroup()
    {
        ConfigDescription description = PagesDescription();
        FakeVariableStore store = new FakeVariableStore()
            .With("demo", "{\"$format\":\"1.0.0\",\"$version\":\"1.0.0\",\"$author\":\"anna.demo\",\"b\":99}")
            .With("demo_schema", SchemaWriter.Write(description));

        ConfigFormViewModel form = Load(store, description: description);

        Assert.That(form.SelectedPage!.Key, Is.EqualTo("second"));
        Assert.That(form.Roots.OfType<PageViewModel>().Last().HasError, Is.True);
        Assert.That(form.Roots.OfType<PageViewModel>().First().HasError, Is.False);
        var group = (GroupViewModel)form.Roots.OfType<PageViewModel>().Last().Children.Single();
        Assert.That(group.IsExpanded, Is.True);
    }

    [Test]
    public void Title_IsTheTitleOfTheConfigInTheLanguageOfTheUser()
    {
        ConfigDescription description = ConfigBuilder
            .Create("anna", "demo")
            .Title("My config")
            .Title("de", "Meine Konfiguration")
            .Text("a", f => f.Label("A").Default("x"))
            .Build()
            .Description;

        Assert.That(Load(new FakeVariableStore(), description: description).Title, Is.EqualTo("My config"));
        Assert.That(
            Load(new FakeVariableStore(), localizer: German, description: description).Title,
            Is.EqualTo("Meine Konfiguration")
        );
    }

    [Test]
    public void Load_NeedsAResultThatWasRead()
    {
        var failed = ReadResult.Failure(new LocalizableText("failure.reading", "host failed"));

        Assert.Throws<ArgumentException>(() =>
            FormLoader.Load(_description, failed, StartValues.Stored, English, () => { }, () => { })
        );
        Assert.Throws<ArgumentNullException>(() =>
            FormLoader.Load(null!, failed, StartValues.Stored, English, () => { }, () => { })
        );
        Assert.Throws<ArgumentNullException>(() =>
            FormLoader.Load(_description, null!, StartValues.Stored, English, () => { }, () => { })
        );
        Assert.Throws<ArgumentNullException>(() =>
            FormLoader.Load(
                _description,
                Read(new FakeVariableStore()),
                StartValues.Stored,
                null!,
                () => { },
                () => { }
            )
        );
    }

    private static ConfigDescription ModelDescription() =>
        ConfigBuilder.Create("anna", "demo").Text("t", f => f.Label("T")).Build().Description;

    private static ConfigDescription PagesDescription() =>
        ConfigBuilder
            .Create("anna", "demo")
            .Page("first", p => p.Title("First").Text("a", f => f.Label("A").Default("x")))
            .Page("second", p =>
                p.Title("Second")
                    .Group("g", g => g.Title("G").Integer("b", f => f.Label("B").Min(0).Max(10).Default(1)))
            )
            .Build()
            .Description;
}
