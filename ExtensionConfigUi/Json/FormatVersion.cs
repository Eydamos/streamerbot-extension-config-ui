using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Json;

/// <summary>How a stored <c>$format</c> relates to the format this library writes and reads.</summary>
internal enum FormatStatus
{
    /// <summary>The same major version. A newer minor version is readable, see <see cref="FormatVersion.IsNewerMinor"/>.</summary>
    Supported,

    /// <summary>There is no <c>$format</c>.</summary>
    Missing,

    /// <summary>The <c>$format</c> is not a semantic version.</summary>
    Invalid,

    /// <summary>The data was written by a newer library with an incompatible format, so it must not be read.</summary>
    NewerMajor,

    /// <summary>The data uses an older major version that this library no longer reads.</summary>
    OlderMajor,
}

/// <summary>The version of the JSON data format (<c>$format</c>) that this library writes.</summary>
internal static class FormatVersion
{
    public const string CurrentText = "1.0.0";

    public static SemanticVersion Current { get; } = Parse(CurrentText);

    /// <summary>Compares a stored <c>$format</c> with <see cref="Current"/>. <paramref name="version"/> is the parsed value, or <see cref="SemanticVersion.Zero"/>.</summary>
    public static FormatStatus Check(string? text, out SemanticVersion version)
    {
        version = SemanticVersion.Zero;
        if (text is null)
        {
            return FormatStatus.Missing;
        }

        if (!SemanticVersion.TryParse(text, out version))
        {
            return FormatStatus.Invalid;
        }

        if (version.Major > Current.Major)
        {
            return FormatStatus.NewerMajor;
        }

        return version.Major < Current.Major ? FormatStatus.OlderMajor : FormatStatus.Supported;
    }

    /// <summary>True if the version is newer than the format this library knows (same major, newer minor or patch).</summary>
    public static bool IsNewerMinor(SemanticVersion version) => version.CompareTo(Current) > 0;

    private static SemanticVersion Parse(string text) =>
        SemanticVersion.TryParse(text, out SemanticVersion version) ? version : SemanticVersion.Zero;
}
