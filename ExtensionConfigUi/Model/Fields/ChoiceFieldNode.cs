using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>One option out of a list.</summary>
internal sealed class ChoiceFieldNode : FieldNode
{
    public ChoiceFieldNode(
        string key,
        LocalizedText label,
        LocalizedText? help,
        bool required,
        IEnumerable<ChoiceOption> options,
        string? defaultValue
    )
        : base(key, label, help, required)
    {
        Options = ReadOnlyLists.Copy(options);
        Default = defaultValue;
    }

    public IReadOnlyList<ChoiceOption> Options { get; }

    public string? Default { get; }
}
