using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.Api;

/// <summary>A problem that does not stop the library, for example a stored value that was replaced by its default.</summary>
public sealed class ConfigWarning
{
    internal ConfigWarning(ConfigWarningCode code, string message, string? key = null)
    {
        Code = code;
        Message = Guard.NotNull(message, nameof(message));
        Key = key;
    }

    /// <summary>What kind of warning this is.</summary>
    public ConfigWarningCode Code { get; }

    /// <summary>What happened, in English.</summary>
    public string Message { get; }

    /// <summary>The key of the affected field, or <c>null</c> if the warning concerns the whole config.</summary>
    public string? Key { get; }

    public override string ToString() => Key is null ? Message : "[" + Key + "] " + Message;
}
