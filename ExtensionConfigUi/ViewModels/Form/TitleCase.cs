using System.Globalization;
using System.Linq;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;

namespace ExtensionConfigUi.ViewModels.Form;

/// <summary>The title of a config that has no title of its own: its name, written as words.</summary>
internal static class TitleCase
{
    private static readonly char[] _separator = { '_' };

    /// <summary>The title of the config in the language of the user, or its name as words if it has no title.</summary>
    public static string Of(ConfigDescription description, CultureInfo culture) =>
        Guard.NotNull(description, nameof(description)).Title?.Resolve(culture) ?? FromName(description.Name);

    /// <summary>Underscores become spaces and every word starts with a capital letter: <c>subathon_timer</c> becomes <c>Subathon Timer</c>. It does not depend on the language.</summary>
    public static string FromName(string name) =>
        string.Join(
            " ",
            Guard
                .NotNull(name, nameof(name))
                .Split(_separator, System.StringSplitOptions.RemoveEmptyEntries)
                .Select(word => char.ToUpperInvariant(word[0]) + word.Substring(1))
        );
}
