namespace ExtensionConfigUi.Api.Exceptions;

/// <summary>
/// Thrown when the stored config cannot be read at all: the host failed, the schema is unreadable or invalid, or the
/// stored data needs a newer version of the library.
/// </summary>
public sealed class ConfigUnreadableException : ConfigException
{
    internal ConfigUnreadableException(string message)
        : base(message) { }
}
