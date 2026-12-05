using System;
using Semver;

namespace ExtensionConfigUi.Text;

/// <summary>
/// A semantic version (SemVer 2.0). A thin wrapper around <see cref="SemVersion"/> from the Semver.dll that Streamer.bot
/// ships, so only this file depends on that library. Comparison uses the precedence rules of the specification: build
/// metadata does not count.
/// </summary>
internal sealed class SemanticVersion : IComparable<SemanticVersion>
{
    private readonly SemVersion _version;

    private SemanticVersion(SemVersion version)
    {
        _version = version;
    }

    /// <summary>Parses a strict SemVer 2.0 string such as <c>1.2.3</c> or <c>1.2.3-beta.1+build.5</c>.</summary>
    public static bool TryParse(string? text, out SemanticVersion version)
    {
        if (text is not null && SemVersion.TryParse(text, SemVersionStyles.Strict, out SemVersion? parsed))
        {
            version = new SemanticVersion(parsed);
            return true;
        }

        version = Zero;
        return false;
    }

    /// <summary>The version <c>0.0.0</c>, a placeholder that is never shown for a valid description.</summary>
    public static SemanticVersion Zero { get; } = new(new SemVersion(0, 0, 0));

    /// <summary>The major part of the version.</summary>
    public int Major => (int)_version.Major;

    /// <summary>The same version without the build metadata, for example <c>1.2.3</c> for <c>1.2.3+build.5</c>.</summary>
    public SemanticVersion WithoutMetadata() => new(_version.WithoutMetadata());

    public int CompareTo(SemanticVersion? other) => other is null ? 1 : _version.ComparePrecedenceTo(other._version);

    public override string ToString() => _version.ToString();
}
