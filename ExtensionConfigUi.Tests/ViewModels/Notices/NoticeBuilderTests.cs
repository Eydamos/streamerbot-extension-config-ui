using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Notices;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.ViewModels.Notices;

[TestFixture]
public class NoticeBuilderTests
{
    private static readonly ConfigDescription _description = Description(Integer("volume"), TextField("name"));

    private static FormNotice Notice(
        ConfigWarningCode code,
        string? key = null,
        UiLocalizer? localizer = null,
        params string[] args
    ) =>
        NoticeBuilder.FromWarning(
            new ConfigWarning(code, "English message.", key, args),
            _description,
            localizer ?? English
        );

    [Test]
    public void FromWarning_UnreadableValues_NamesTheVariableAndTheBackup()
    {
        FormNotice notice = Notice(ConfigWarningCode.UnreadableValues, null, null, "demo");

        Assert.That(notice.Severity, Is.EqualTo(NoticeSeverity.Warning));
        Assert.That(notice.Text, Does.Contain("\"demo\"").And.Contain("\"demo_backup\""));
        Assert.That(notice.FieldKey, Is.Null);
    }

    [Test]
    public void FromWarning_InvalidValue_NamesTheLabelOfTheField()
    {
        FormNotice notice = Notice(ConfigWarningCode.InvalidValue, "volume");

        Assert.That(notice.Text, Does.Contain("\"volume\""));
        Assert.That(notice.FieldKey, Is.EqualTo("volume"));
    }

    [Test]
    public void FromWarning_UsesTheKeyIfTheKeyIsNoField()
    {
        Assert.That(Notice(ConfigWarningCode.InvalidValue, "gone").Text, Does.Contain("\"gone\""));
        Assert.That(Notice(ConfigWarningCode.InvalidValue).Text, Does.Contain("\"\""));
    }

    [Test]
    public void FromWarning_OptionRemoved_ListsTheOptions()
    {
        FormNotice notice = Notice(ConfigWarningCode.OptionRemoved, "volume", null, "x", "y");

        Assert.That(notice.Text, Does.Contain("x, y"));
    }

    [Test]
    public void FromWarning_ValueOutOfRangeAndVersionUnknown_HaveTheirOwnText()
    {
        Assert.That(Notice(ConfigWarningCode.ValueOutOfRange, "volume").Text, Does.Contain("does not fit"));
        Assert.That(Notice(ConfigWarningCode.VersionUnknown).Text, Does.Contain("version"));
    }

    [Test]
    public void FromWarning_Versions_NameTheVersions()
    {
        Assert.That(Notice(ConfigWarningCode.StoredVersionNewer, null, null, "1.9.0").Text, Does.Contain("1.9.0"));
        FormNotice mismatch = Notice(ConfigWarningCode.VersionMismatch, null, null, "1.2.0", "1.1.0");
        Assert.That(mismatch.Text, Does.Contain("1.2.0").And.Contain("1.1.0"));
    }

    [Test]
    public void FromWarning_BackupIsInformationAndRollbackIsAnError()
    {
        FormNotice backup = Notice(ConfigWarningCode.BackupCreated, null, null, "demo", "demo_backup");
        FormNotice rollback = Notice(ConfigWarningCode.RollbackFailed, null, null, "demo_schema", "host failed");

        Assert.That(backup.Severity, Is.EqualTo(NoticeSeverity.Information));
        Assert.That(backup.Text, Does.Contain("demo_backup"));
        Assert.That(rollback.Severity, Is.EqualTo(NoticeSeverity.Error));
        Assert.That(rollback.Text, Does.Contain("host failed"));
    }

    [Test]
    public void FromWarning_OwnerMismatch_KnowsTheOwnerOrNot()
    {
        FormNotice known = Notice(ConfigWarningCode.OwnerMismatch, null, null, "demo", "bob.other", "anna.demo");
        FormNotice unknown = Notice(ConfigWarningCode.OwnerMismatch, null, null, "demo", "", "anna.demo");

        Assert.That(known.Text, Does.Contain("bob.other").And.Contain("anna.demo"));
        Assert.That(unknown.Text, Does.Contain("unknown origin").And.Contain("anna.demo"));
    }

    [Test]
    public void FromWarning_ACodeWithoutATextShowsTheEnglishMessage()
    {
        FormNotice notice = Notice(ConfigWarningCode.MissingValues);

        Assert.That(notice.Text, Is.EqualTo("English message."));
        Assert.That(notice.Severity, Is.EqualTo(NoticeSeverity.Warning));
    }

    [Test]
    public void FromWarning_AWarningWithoutArgumentsStillMakesATextAndNeverThrows()
    {
        foreach (ConfigWarningCode code in Enum.GetValues(typeof(ConfigWarningCode)))
        {
            Assert.DoesNotThrow(() => Notice(code, "volume"), code.ToString());
        }
    }

    [Test]
    public void FromWarning_IsInTheLanguageOfTheUser()
    {
        FormNotice notice = Notice(ConfigWarningCode.StoredVersionNewer, null, German, "1.9.0");

        Assert.That(notice.Text, Does.Contain("neueren Version"));
    }

    [Test]
    public void FromWarning_RejectsNull()
    {
        var warning = new ConfigWarning(ConfigWarningCode.InvalidValue, "m");

        Assert.Throws<ArgumentNullException>(() => NoticeBuilder.FromWarning(null!, _description, English));
        Assert.Throws<ArgumentNullException>(() => NoticeBuilder.FromWarning(warning, null!, English));
        Assert.Throws<ArgumentNullException>(() => NoticeBuilder.FromWarning(warning, _description, null!));
    }

    [TestCase("1.2.0")]
    [TestCase("1.3.0")]
    [TestCase(null)]
    public void ForVersion_HasNoNoteIfTheStoredVersionIsTheSameNewerOrUnknown(string? stored)
    {
        Assert.That(NoticeBuilder.ForVersion(Version(stored), Described("1.2.0"), English), Is.Null);
    }

    [Test]
    public void ForVersion_ANewerDescriptionIsAnInformation()
    {
        FormNotice? notice = NoticeBuilder.ForVersion(Version("1.1.0"), Described("1.3.0"), English);

        Assert.That(notice!.Severity, Is.EqualTo(NoticeSeverity.Information));
        Assert.That(notice.Text, Does.Contain("1.3.0"));
    }

    [Test]
    public void ForVersion_ANewerMajorVersionIsAWarning()
    {
        FormNotice? notice = NoticeBuilder.ForVersion(Version("1.9.0"), Described("2.0.0"), German);

        Assert.That(notice!.Severity, Is.EqualTo(NoticeSeverity.Warning));
        Assert.That(notice.Text, Does.Contain("grundlegend").And.Contain("2.0.0"));
    }

    [Test]
    public void ForVersion_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => NoticeBuilder.ForVersion(null, null!, English));
        Assert.Throws<ArgumentNullException>(() => NoticeBuilder.ForVersion(null, _description, null!));
    }

    [Test]
    public void FormNotice_RejectsNoText()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new FormNotice(NoticeSeverity.Information, null!));
    }

    private static SemanticVersion? Version(string? text) =>
        text is null ? null : ExtensionConfigUi.Tests.Model.ModelTestData.Version(text);

    private static ConfigDescription Described(string version) =>
        new(
            "anna",
            "demo",
            null,
            ExtensionConfigUi.Tests.Model.ModelTestData.Version(version),
            null,
            new Node[] { TextField("name") }
        );
}
