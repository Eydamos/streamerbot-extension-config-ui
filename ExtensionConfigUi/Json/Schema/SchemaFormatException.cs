using System;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>
/// Stops the schema parser at the first fault. It never leaves the schema reader, which turns it into a
/// <see cref="SchemaReadResult"/>.
/// </summary>
internal sealed class SchemaFormatException : Exception
{
    public SchemaFormatException(SchemaReadStatus status, string message)
        : base(message)
    {
        Status = status;
    }

    public SchemaReadStatus Status { get; }
}
