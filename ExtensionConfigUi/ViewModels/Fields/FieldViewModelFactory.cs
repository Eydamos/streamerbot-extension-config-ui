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
    public static FieldViewModel Create(FieldNode field, UiLocalizer localizer)
    {
        Guard.NotNull(localizer, nameof(localizer));
        return Guard.NotNull(field, nameof(field)) switch
        {
            TextFieldNode node => new TextFieldViewModel(node, localizer),
            IntegerFieldNode node => NumberFieldViewModel.ForInteger(node, localizer),
            DecimalFieldNode node => NumberFieldViewModel.ForDecimal(node, localizer),
            BoolFieldNode node => new BoolFieldViewModel(node, localizer),
            ChoiceFieldNode node => new ChoiceFieldViewModel(node, localizer),
            MultiChoiceFieldNode node => new MultiChoiceFieldViewModel(node, localizer),
            TimeFieldNode node => new TimeFieldViewModel(node, localizer),
            DateFieldNode node => new DateFieldViewModel(node, localizer),
            DateTimeFieldNode node => new DateTimeFieldViewModel(node, localizer),
            DurationFieldNode node => new DurationFieldViewModel(node, localizer),
            _ => throw new ArgumentException("Unknown type of field: " + field.GetType().Name, nameof(field)),
        };
    }
}
