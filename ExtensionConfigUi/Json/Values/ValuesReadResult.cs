using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Common;

namespace ExtensionConfigUi.Json.Values;

/// <summary>What the values reader found in the stored text.</summary>
internal enum ValuesReadStatus
{
    /// <summary>Our format was read. Single fields can still carry warnings.</summary>
    Ok,

    /// <summary>There is nothing stored (no variable or an empty text), the values are the defaults.</summary>
    Missing,

    /// <summary>The text is not our format or not valid JSON, the values are the defaults.</summary>
    Unreadable,

    /// <summary>The values were written by a newer library with an incompatible format and were not read.</summary>
    NewerFormat,
}

/// <summary>
/// The result of reading stored values. <see cref="Values"/> is always complete: whatever could not be read is replaced
/// by the default of its field.
/// </summary>
internal sealed class ValuesReadResult
{
    public ValuesReadResult(
        ValuesReadStatus status,
        ConfigValues values,
        JsonMeta? meta,
        IEnumerable<ConfigWarning> warnings
    )
    {
        Status = status;
        Values = Guard.NotNull(values, nameof(values));
        Meta = meta;
        Warnings = ReadOnlyLists.Copy(warnings);
    }

    public ValuesReadStatus Status { get; }

    public ConfigValues Values { get; }

    /// <summary>The metadata of the stored values, or <c>null</c> if there was nothing readable.</summary>
    public JsonMeta? Meta { get; }

    public IReadOnlyList<ConfigWarning> Warnings { get; }
}
