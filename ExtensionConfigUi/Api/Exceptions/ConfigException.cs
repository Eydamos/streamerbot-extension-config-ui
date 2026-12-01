using System;

namespace ExtensionConfigUi.Api.Exceptions;

/// <summary>Base class of the exceptions thrown by the library. Messages are in English.</summary>
public abstract class ConfigException : Exception
{
    protected ConfigException(string message)
        : base(message) { }

    protected ConfigException(string message, Exception innerException)
        : base(message, innerException) { }
}
