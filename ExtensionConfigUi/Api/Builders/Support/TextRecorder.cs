using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Api.Builders.Support;

/// <summary>Records the texts of one label, title or help text in the order the author added them.</summary>
internal sealed class TextRecorder
{
    private const string _english = "en";

    private readonly List<KeyValuePair<string, string>> _entries = new();

    public bool HasEntries => _entries.Count > 0;

    /// <summary>Adds a text for <paramref name="culture"/>, or for English when it is <c>null</c>.</summary>
    public void Add(string? culture, string text)
    {
        _entries.Add(new KeyValuePair<string, string>(culture ?? _english, Guard.NotNull(text, nameof(text))));
    }

    /// <summary>The recorded texts. Without any entry the text is empty, the validator then reports the missing English text.</summary>
    public LocalizedText ToText() => new(_entries);

    /// <summary>The recorded texts, or <c>null</c> if the author did not set the text.</summary>
    public LocalizedText? ToTextOrNull() => HasEntries ? ToText() : null;
}
