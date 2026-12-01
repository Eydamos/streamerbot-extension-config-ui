using System.Linq;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.ViewModels.Form;

/// <summary>The title of a config that has no title of its own: its name, written as words.</summary>
internal static class TitleCase
{
    private static readonly char[] _separator = { '_' };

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
