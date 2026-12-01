namespace ExtensionConfigUi.Api.Exceptions;

/// <summary>Thrown when a config is not set up: its schema variable is missing. Run the setup action of the extension.</summary>
public sealed class ConfigNotFoundException : ConfigException
{
    internal ConfigNotFoundException(string message)
        : base(message) { }
}
