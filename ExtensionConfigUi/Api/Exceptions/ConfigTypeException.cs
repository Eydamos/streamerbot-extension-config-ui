namespace ExtensionConfigUi.Api.Exceptions;

/// <summary>Thrown when a field cannot be read as the requested type, or when its value does not fit that type.</summary>
public sealed class ConfigTypeException : ConfigException
{
    internal ConfigTypeException(string message)
        : base(message) { }
}
