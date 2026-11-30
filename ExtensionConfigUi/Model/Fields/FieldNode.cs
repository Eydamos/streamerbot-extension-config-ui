using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A node that holds a value. Every field has a label, an optional help text and a required flag.</summary>
internal abstract class FieldNode : Node
{
    protected FieldNode(string key, LocalizedText label, LocalizedText? help, bool required)
        : base(key)
    {
        Label = Guard.NotNull(label, nameof(label));
        Help = help;
        Required = required;
    }

    public LocalizedText Label { get; }

    public LocalizedText? Help { get; }

    public bool Required { get; }
}
