using System.Reflection;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Flow.Session;

/// <summary>The version of the installed library, and the check against the version that a config needs.</summary>
internal static class LibraryVersion
{
    /// <summary>
    /// The version of this library, from the version that MinVer writes into the assembly, without the build metadata.
    /// It is <c>0.0.0</c> if the assembly has no valid version, then every required version is too high.
    /// </summary>
    public static SemanticVersion Installed { get; } =
        Parse(
            typeof(LibraryVersion)
                .Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion
        );

    /// <summary>Parses an informational version such as <c>0.4.1-alpha.0.3+5f2a</c>. The build metadata is dropped.</summary>
    public static SemanticVersion Parse(string? informationalVersion) =>
        SemanticVersion.TryParse(informationalVersion, out SemanticVersion version)
            ? version.WithoutMetadata()
            : SemanticVersion.Zero;

    /// <summary>
    /// <c>true</c> if <paramref name="installed"/> is older than <paramref name="required"/>. A prerelease is older than its
    /// release, so a build before the release does not meet the version of the release.
    /// </summary>
    public static bool IsTooOld(SemanticVersion installed, SemanticVersion? required) =>
        required is not null && installed.CompareTo(required) < 0;
}
