using System;
using System.Linq;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Session;

namespace ExtensionConfigUi.Flow.Show;

/// <summary>Makes the public result from the end of a session.</summary>
internal static class ResultMapper
{
    public static ConfigUiResult Map(SessionOutcome outcome) =>
        new(
            StatusOf(outcome.Status),
            outcome.Message,
            outcome.Warnings,
            outcome.Conflicts.Select(conflict => new ConfigConflict(
                conflict.VariableName,
                conflict.StoredAuthor,
                conflict.NewAuthor
            )),
            outcome.InstalledVersion,
            outcome.RequiredVersion
        );

    private static ConfigUiStatus StatusOf(SessionStatus status) =>
        status switch
        {
            SessionStatus.Saved => ConfigUiStatus.Saved,
            SessionStatus.Cancelled => ConfigUiStatus.Cancelled,
            SessionStatus.Conflict => ConfigUiStatus.Conflict,
            SessionStatus.Failed => ConfigUiStatus.Failed,
            SessionStatus.LibraryTooOld => ConfigUiStatus.LibraryTooOld,
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
        };
}
