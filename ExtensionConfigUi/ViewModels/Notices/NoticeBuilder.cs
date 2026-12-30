using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Notices;

/// <summary>Turns the warnings of reading and saving, and the version of the stored values, into messages for the user.</summary>
internal static class NoticeBuilder
{
    /// <summary>
    /// The message for a warning, in the language of the user. A warning with a code that has no text of its own is shown
    /// with its English message, so no warning is lost.
    /// </summary>
    public static FormNotice FromWarning(ConfigWarning warning, ConfigDescription description, UiLocalizer localizer)
    {
        Guard.NotNull(warning, nameof(warning));
        Guard.NotNull(description, nameof(description));
        Guard.NotNull(localizer, nameof(localizer));
        IReadOnlyList<string> args = warning.Args;
        // The label of the field, only for the codes that name a field.
        string Label() => LabelOf(warning.Key, description, localizer);
        FormNotice Make(NoticeSeverity severity, string key, params object[] values) =>
            new(severity, localizer.Get(key, values), warning.Key);

        return warning.Code switch
        {
            ConfigWarningCode.UnreadableValues => Make(
                NoticeSeverity.Warning,
                NoticeKeys.UnreadableValues,
                Arg(args, 0),
                VariableNames.Backup(description.Name)
            ),
            ConfigWarningCode.InvalidValue => Make(NoticeSeverity.Warning, NoticeKeys.InvalidValue, Label()),
            ConfigWarningCode.OptionRemoved => Make(
                NoticeSeverity.Warning,
                NoticeKeys.OptionRemoved,
                Label(),
                string.Join(", ", args)
            ),
            ConfigWarningCode.ValueOutOfRange => Make(NoticeSeverity.Warning, NoticeKeys.ValueOutOfRange, Label()),
            ConfigWarningCode.VersionUnknown => Make(NoticeSeverity.Warning, NoticeKeys.VersionUnknown),
            ConfigWarningCode.StoredVersionNewer => Make(
                NoticeSeverity.Warning,
                NoticeKeys.StoredVersionNewer,
                Arg(args, 0)
            ),
            ConfigWarningCode.VersionMismatch => Make(
                NoticeSeverity.Warning,
                NoticeKeys.VersionMismatch,
                Arg(args, 0),
                Arg(args, 1)
            ),
            ConfigWarningCode.BackupCreated => Make(
                NoticeSeverity.Information,
                NoticeKeys.BackupCreated,
                Arg(args, 0),
                Arg(args, 1)
            ),
            ConfigWarningCode.RollbackFailed => Make(
                NoticeSeverity.Error,
                NoticeKeys.RollbackFailed,
                Arg(args, 0),
                Arg(args, 1)
            ),
            ConfigWarningCode.OwnerMismatch => Arg(args, 1).Length == 0
                ? Make(NoticeSeverity.Warning, NoticeKeys.OwnerMismatchUnknown, Arg(args, 0), Arg(args, 2))
                : Make(NoticeSeverity.Warning, NoticeKeys.OwnerMismatch, Arg(args, 0), Arg(args, 1), Arg(args, 2)),
            _ => new FormNotice(NoticeSeverity.Warning, warning.Message, warning.Key),
        };
    }

    /// <summary>
    /// A note if the description is newer than the stored values. A higher major version is a bigger change than a higher
    /// minor or patch version, so the note is a warning then. There is no note if the stored version is the same or newer
    /// (a newer one is already a warning of its own), or unknown.
    /// </summary>
    public static FormNotice? ForVersion(
        SemanticVersion? storedVersion,
        ConfigDescription description,
        UiLocalizer localizer
    )
    {
        Guard.NotNull(description, nameof(description));
        Guard.NotNull(localizer, nameof(localizer));
        if (storedVersion is null || storedVersion.CompareTo(description.Version) >= 0)
        {
            return null;
        }

        string version = description.Version.ToString();
        return description.Version.Major > storedVersion.Major
            ? new FormNotice(NoticeSeverity.Warning, localizer.Get(NoticeKeys.VersionChangedMajor, version))
            : new FormNotice(NoticeSeverity.Information, localizer.Get(NoticeKeys.VersionUpdated, version));
    }

    // A warning that was made without its arguments still gives a text, with an empty place for the value.
    private static string Arg(IReadOnlyList<string> args, int index) => index < args.Count ? args[index] : string.Empty;

    // The label of the field in the language of the user. The key itself is the fallback for a key that is no field.
    private static string LabelOf(string? key, ConfigDescription description, UiLocalizer localizer) =>
        key is not null && description.FindByKey(key) is FieldNode field
            ? field.Label.Resolve(localizer.Culture)
            : key ?? string.Empty;
}
