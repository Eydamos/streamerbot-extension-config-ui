using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Model.Containers;

namespace ExtensionConfigUi.Storage.Ownership;

/// <summary>
/// Compares the stored <c>$version</c> values. A lower stored version is not a problem and stays silent, the core
/// loads the values with the new schema. The comparison follows the SemVer precedence.
/// </summary>
internal static class VersionCheck
{
    /// <summary>A warning if the stored version is newer than the description, for example after a downgrade.</summary>
    public static ConfigWarning? StoredVersionNewer(JsonMeta? stored, ConfigDescription description)
    {
        if (stored?.Version is null || stored.Version.CompareTo(description.Version) <= 0)
        {
            return null;
        }

        return new ConfigWarning(
            ConfigWarningCode.StoredVersionNewer,
            "The stored version "
                + stored.Version
                + " is newer than the version "
                + description.Version
                + " of the description."
        );
    }

    /// <summary>A warning if the values and the schema have different versions, for example after an interrupted save.</summary>
    public static ConfigWarning? VersionMismatch(JsonMeta? values, JsonMeta? schema)
    {
        if (values?.Version is null || schema?.Version is null || values.Version.CompareTo(schema.Version) == 0)
        {
            return null;
        }

        return new ConfigWarning(
            ConfigWarningCode.VersionMismatch,
            "The values have the version "
                + values.Version
                + " but the schema has the version "
                + schema.Version
                + ". A save may have been interrupted."
        );
    }
}
