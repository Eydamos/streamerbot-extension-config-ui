using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Validation.Input.Errors;

namespace ExtensionConfigUi.ViewModels.Fields.Temporal;

/// <summary>
/// A field whose value is a span of time that the user types in boxes, one for each part. A time of day and a duration
/// differ only in their parts, so the input brings them and this class does the rest.
/// </summary>
internal abstract class TimePartsFieldViewModel<TInput> : FieldViewModel
    where TInput : TimePartsInput
{
    protected TimePartsFieldViewModel(FieldNode node, UiLocalizer localizer, TInput parts)
        : base(node, localizer)
    {
        Parts = parts;
        Units = new UnitLabels(localizer);
        parts.PropertyChanged += (_, _) => Refresh();
    }

    /// <summary>The names of the parts, in the language of the user.</summary>
    public UnitLabels Units { get; }

    protected TInput Parts { get; }

    public override void Clear() => Parts.Clear();

    protected override string InputSignature => Parts.Signature;

    protected override InputError? FindInputProblem() => Parts.FindProblem(Key);

    protected override object? ReadValue() => Parts.Value;

    protected override void LoadInput(object? value) => Parts.Load((TimeSpan?)value);
}
