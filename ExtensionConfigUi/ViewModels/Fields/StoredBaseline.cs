namespace ExtensionConfigUi.ViewModels.Fields;

/// <summary>What is stored for a field, so the window can mark the field as "new" or "changed".</summary>
/// <param name="Value">The stored value.</param>
/// <param name="WasReplaced">The stored value was replaced while loading, so the field differs from it.</param>
/// <param name="IsNew">The field is missing in the stored values, because it was added after they were saved.</param>
internal sealed record StoredBaseline(object? Value, bool WasReplaced, bool IsNew);
