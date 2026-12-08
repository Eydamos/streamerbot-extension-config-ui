using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Storage.Ownership;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Storage.Ownership;

[TestFixture]
public class VersionCheckTests
{
    // The description of the test data has the version 1.2.0.
    private static JsonMeta? Meta(string? version) =>
        OwnershipCheck
            .Classify("demo", StorageTestData.Values("1.0.0", "anna.demo", version), StorageTestData.OwnerId)
            .Meta;

    [TestCase("1.2.1")]
    [TestCase("1.3.0")]
    [TestCase("2.0.0", Description = "major jump")]
    [TestCase("1.2.1-beta", Description = "pre-release of a later patch")]
    public void StoredVersionNewer_HigherThanTheDescription_Warns(string stored)
    {
        ConfigWarning? warning = VersionCheck.StoredVersionNewer(Meta(stored), StorageTestData.Description);

        Assert.That(warning, Is.Not.Null);
        Assert.That(warning!.Code, Is.EqualTo(ConfigWarningCode.StoredVersionNewer));
        Assert.That(warning.Message, Does.Contain(stored).And.Contain("1.2.0"));
        Assert.That(string.Join("|", warning.Args), Is.EqualTo(stored + "|1.2.0"));
    }

    [TestCase("1.2.0", Description = "same")]
    [TestCase("1.1.9")]
    [TestCase("0.9.0", Description = "lower major")]
    [TestCase("1.2.0-beta", Description = "pre-release is lower")]
    public void StoredVersionNewer_SameOrLower_IsSilent(string stored)
    {
        Assert.That(VersionCheck.StoredVersionNewer(Meta(stored), StorageTestData.Description), Is.Null);
    }

    [Test]
    public void StoredVersionNewer_NoMetadataOrUnusableVersion_IsSilent()
    {
        Assert.That(VersionCheck.StoredVersionNewer(null, StorageTestData.Description), Is.Null);
        Assert.That(VersionCheck.StoredVersionNewer(Meta(null), StorageTestData.Description), Is.Null);
        Assert.That(VersionCheck.StoredVersionNewer(Meta("nope"), StorageTestData.Description), Is.Null);
    }

    [Test]
    public void VersionMismatch_DifferentVersions_Warns()
    {
        ConfigWarning? warning = VersionCheck.VersionMismatch(Meta("1.2.0"), Meta("1.1.0"));

        Assert.That(warning, Is.Not.Null);
        Assert.That(warning!.Code, Is.EqualTo(ConfigWarningCode.VersionMismatch));
        Assert.That(warning.Message, Does.Contain("1.2.0").And.Contain("1.1.0"));
        Assert.That(string.Join("|", warning.Args), Is.EqualTo("1.2.0|1.1.0"));
    }

    [Test]
    public void VersionMismatch_SameVersion_IsSilent()
    {
        Assert.That(VersionCheck.VersionMismatch(Meta("1.2.0"), Meta("1.2.0")), Is.Null);
    }

    [Test]
    public void VersionMismatch_MissingMetadataOrVersion_IsSilent()
    {
        Assert.That(VersionCheck.VersionMismatch(null, Meta("1.2.0")), Is.Null);
        Assert.That(VersionCheck.VersionMismatch(Meta("1.2.0"), null), Is.Null);
        Assert.That(VersionCheck.VersionMismatch(Meta(null), Meta("1.2.0")), Is.Null);
        Assert.That(VersionCheck.VersionMismatch(Meta("1.2.0"), Meta("nope")), Is.Null);
    }
}
