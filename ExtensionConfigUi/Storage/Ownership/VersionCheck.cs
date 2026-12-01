using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Text;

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
                + " of the description.",
            null,
            stored.Version.ToString(),
            description.Version.ToString()
        );
    }

    /// <summary>A warning if the values and the schema have different versions, for example after an interrupted save.</summary>
    public static ConfigWarning? VersionMismatch(JsonMeta? values, JsonMeta? schema) =>
        VersionMismatch(values?.Version, schema?.Version);

    /// <inheritdoc cref="VersionMismatch(JsonMeta,JsonMeta)"/>
    public static ConfigWarning? VersionMismatch(SemanticVersion? values, SemanticVersion? schema)
    {
        if (values is null || schema is null || values.CompareTo(schema) == 0)
        {
            return null;
        }

        return new ConfigWarning(
            ConfigWarningCode.VersionMismatch,
            "The values have the version "
                + values
                + " but the schema has the version "
                + schema
                + ". A save may have been interrupted.",
            null,
            values.ToString(),
            schema.ToString()
        );
    }
}
