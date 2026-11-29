namespace ExtensionConfigUi.Text;

/// <summary>One text in one language. <see cref="IsCultureValid"/> is false when the language key has a bad syntax.</summary>
internal sealed class LocalizedEntry
{
    public LocalizedEntry(string culture, string text, bool isCultureValid)
    {
        Culture = culture;
        Text = text;
        IsCultureValid = isCultureValid;
    }

    public string Culture { get; }

    public string Text { get; }

    public bool IsCultureValid { get; }
}
