namespace ExtensionConfigUi.Api.Exceptions;

/// <summary>Thrown when a key is not a field of the config. After an update of the extension the setup action may have to run again.</summary>
public sealed class ConfigKeyException : ConfigException
{
    internal ConfigKeyException(string message)
        : base(message) { }
}
