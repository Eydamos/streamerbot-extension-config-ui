using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>What the schema reader found in the stored text.</summary>
internal enum SchemaReadStatus
{
    /// <summary>The schema was read and checked, <see cref="SchemaReadResult.Description"/> is set.</summary>
    Ok,

    /// <summary>The text is not a schema of this library (not JSON, a part is missing or has the wrong form).</summary>
    Unreadable,

    /// <summary>The schema was written by a newer library with an incompatible format and was not read.</summary>
    NewerFormat,

    /// <summary>The schema is readable but wrong: an unknown type or property, or it breaks the rules for a description.</summary>
    Invalid,
}

/// <summary>The result of reading a schema. Only <see cref="SchemaReadStatus.Ok"/> has a description.</summary>
internal sealed class SchemaReadResult
{
    private SchemaReadResult(
        SchemaReadStatus status,
        ConfigDescription? description,
        string message,
        IEnumerable<ConfigProblem> problems
    )
    {
        Status = status;
        Description = description;
        Message = message;
        Problems = ReadOnlyLists.Copy(problems);
    }

    public SchemaReadStatus Status { get; }

    /// <summary>The checked description, or <c>null</c> if the schema could not be used.</summary>
    public ConfigDescription? Description { get; }

    /// <summary>Why the schema could not be used, in English, with the path of the faulty part. Empty for <see cref="SchemaReadStatus.Ok"/>.</summary>
    public string Message { get; }

    /// <summary>The broken rules of an <see cref="SchemaReadStatus.Invalid"/> schema, if the failure came from the validator.</summary>
    public IReadOnlyList<ConfigProblem> Problems { get; }

    public static SchemaReadResult Success(ConfigDescription description) =>
        new(
            SchemaReadStatus.Ok,
            Guard.NotNull(description, nameof(description)),
            string.Empty,
            Array.Empty<ConfigProblem>()
        );

    public static SchemaReadResult Failure(SchemaReadStatus status, string message) =>
        new(status, null, Guard.NotNull(message, nameof(message)), Array.Empty<ConfigProblem>());

    public static SchemaReadResult Invalid(string message, IEnumerable<ConfigProblem> problems) =>
        new(SchemaReadStatus.Invalid, null, Guard.NotNull(message, nameof(message)), problems);
}
