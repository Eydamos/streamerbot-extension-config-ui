using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A yes/no value. It is always required and has a default (false unless set). Also used for group switches.</summary>
internal sealed class BoolFieldNode : FieldNode
{
    public BoolFieldNode(string key, LocalizedText label, LocalizedText? help, bool defaultValue, bool asCheckbox)
        : base(key, label, help, required: true)
    {
        Default = defaultValue;
        AsCheckbox = asCheckbox;
    }

    public bool Default { get; }

    public bool AsCheckbox { get; }
}
