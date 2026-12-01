namespace ExtensionConfigUi.Api;

/// <summary>Thrown when a field is empty and the call has no fallback.</summary>
public sealed class ConfigEmptyValueException : ConfigException
{
    internal ConfigEmptyValueException(string message)
        : base(message) { }
}
