using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>What every field has in the schema: a label, a help text and (except for a bool) if it is required.</summary>
internal sealed class FieldHead
{
    public FieldHead(LocalizedText label, LocalizedText? help, bool required)
    {
        Label = label;
        Help = help;
        Required = required;
    }

    public LocalizedText Label { get; }

    public LocalizedText? Help { get; }

    public bool Required { get; }
}
