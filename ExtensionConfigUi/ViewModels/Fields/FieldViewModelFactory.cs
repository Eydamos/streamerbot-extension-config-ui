using System;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Fields.Choices;
using ExtensionConfigUi.ViewModels.Fields.Numbers;
using ExtensionConfigUi.ViewModels.Fields.Temporal;

namespace ExtensionConfigUi.ViewModels.Fields;

/// <summary>Creates the view model for the model of a field.</summary>
internal static class FieldViewModelFactory
{
    public static FieldViewModel Create(FieldNode field, UiText text)
    {
        Guard.NotNull(text, nameof(text));
        return Guard.NotNull(field, nameof(field)) switch
        {
            TextFieldNode node => new TextFieldViewModel(node, text),
            IntegerFieldNode node => NumberFieldViewModel.ForInteger(node, text),
            DecimalFieldNode node => NumberFieldViewModel.ForDecimal(node, text),
            BoolFieldNode node => new BoolFieldViewModel(node, text),
            ChoiceFieldNode node => new ChoiceFieldViewModel(node, text),
            MultiChoiceFieldNode node => new MultiChoiceFieldViewModel(node, text),
            TimeFieldNode node => new TimeFieldViewModel(node, text),
            DateFieldNode node => new DateFieldViewModel(node, text),
            DateTimeFieldNode node => new DateTimeFieldViewModel(node, text),
            DurationFieldNode node => new DurationFieldViewModel(node, text),
            _ => throw new ArgumentException("Unknown type of field: " + field.GetType().Name, nameof(field)),
        };
    }
}
