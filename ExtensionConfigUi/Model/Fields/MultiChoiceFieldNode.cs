using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>Several options out of a list. The value is the list of the chosen option values.</summary>
internal sealed class MultiChoiceFieldNode : FieldNode
{
    public MultiChoiceFieldNode(
        string key,
        LocalizedText label,
        LocalizedText? help,
        bool required,
        IEnumerable<ChoiceOption> options,
        IEnumerable<string>? defaultValue,
        int? minSelected,
        int? maxSelected,
        bool asList
    )
        : base(key, label, help, required)
    {
        Options = ReadOnlyLists.Copy(options);
        Default = defaultValue is null ? null : ReadOnlyLists.Copy(defaultValue);
        MinSelected = minSelected;
        MaxSelected = maxSelected;
        AsList = asList;
    }

    public IReadOnlyList<ChoiceOption> Options { get; }

    /// <summary>The preselected option values, or <c>null</c> if there is no default.</summary>
    public IReadOnlyList<string>? Default { get; }

    public int? MinSelected { get; }

    public int? MaxSelected { get; }

    public bool AsList { get; }
}
