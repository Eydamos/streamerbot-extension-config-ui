using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage.Ownership;

namespace ExtensionConfigUi.Storage.Reading;

/// <summary>The warnings that reading a config reports.</summary>
internal static class ReadWarnings
{
    public static List<ConfigWarning> Collect(OwnershipReport report, ConfigDescription description)
    {
        var warnings = new List<ConfigWarning>();
        if (report.ValuesUnreadable)
        {
            warnings.Add(
                new ConfigWarning(
                    ConfigWarningCode.UnreadableValues,
                    "The variable '"
                        + report.Values.VariableName
                        + "' holds data that this library cannot read. Saving backs it up first.",
                    null,
                    report.Values.VariableName
                )
            );
        }

        // The warnings of reading concern only values of this extension, the user decides about foreign values.
        if (report.Values.State == OwnerState.Ours && report.StoredValues is not null)
        {
            warnings.AddRange(report.StoredValues.Warnings);
            AddIfNotNull(warnings, VersionCheck.StoredVersionNewer(report.Values.Meta, description));
        }

        AddIfNotNull(warnings, VersionCheck.VersionMismatch(report.Values.Meta, report.Schema.Meta));
        return warnings;
    }

    private static void AddIfNotNull(List<ConfigWarning> warnings, ConfigWarning? warning)
    {
        if (warning is not null)
        {
            warnings.Add(warning);
        }
    }
}
