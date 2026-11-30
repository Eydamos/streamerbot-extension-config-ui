using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>One option of a choice: the value that is stored and the label that is shown.</summary>
internal sealed class ChoiceOption
{
    public ChoiceOption(string value, LocalizedText label)
    {
        Value = Guard.NotNull(value, nameof(value));
        Label = Guard.NotNull(label, nameof(label));
    }

    public string Value { get; }

    public LocalizedText Label { get; }

    /// <summary>True if one of the options has this value.</summary>
    public static bool Has(IReadOnlyList<ChoiceOption> options, string value)
    {
        foreach (ChoiceOption option in options)
        {
            if (option.Value == value)
            {
                return true;
            }
        }

        return false;
    }
}
