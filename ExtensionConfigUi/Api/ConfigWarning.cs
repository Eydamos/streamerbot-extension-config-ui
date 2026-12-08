using System.Collections.Generic;
using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.Api;

/// <summary>A problem that does not stop the library, for example a stored value that was replaced by its default.</summary>
public sealed class ConfigWarning
{
    internal ConfigWarning(ConfigWarningCode code, string message, string? key = null, params string[] args)
    {
        Code = code;
        Message = Guard.NotNull(message, nameof(message));
        Key = key;
        Args = ReadOnlyLists.Copy(Guard.NotNull(args, nameof(args)));
    }

    /// <summary>What kind of warning this is.</summary>
    public ConfigWarningCode Code { get; }

    /// <summary>What happened, in English.</summary>
    public string Message { get; }

    /// <summary>The key of the affected field, or <c>null</c> if the warning concerns the whole config.</summary>
    public string? Key { get; }

    /// <summary>
    /// The values that the message is made of, such as a variable name or a version, in the order the text of the code
    /// needs them. The library uses them to show the warning in the language of the user.
    /// </summary>
    internal IReadOnlyList<string> Args { get; }

    public override string ToString() => Key is null ? Message : "[" + Key + "] " + Message;
}
