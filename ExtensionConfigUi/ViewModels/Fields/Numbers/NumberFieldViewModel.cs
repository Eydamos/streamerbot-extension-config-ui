using System;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Parsing;

namespace ExtensionConfigUi.ViewModels.Fields.Numbers;

/// <summary>
/// A whole number or a decimal number. The user types text, which is read strictly in the language of the user. A text
/// that is no number is kept as it is, so the window can show it and its error. Both kinds of numbers share this class: they
/// differ only in the parser and in the type of the value.
/// </summary>
internal sealed class NumberFieldViewModel : FieldViewModel
{
    // Without a step of its own, the slider moves by 1 for whole numbers and by 0.05 for decimal numbers (a step that only
    // the controls use, the rules check only a step that the author set).
    private const decimal _defaultDecimalSliderStep = 0.05m;

    private readonly bool _isWhole;
    private string _inputText = string.Empty;

    private NumberFieldViewModel(
        FieldNode node,
        UiText text,
        bool isWhole,
        decimal? min,
        decimal? max,
        decimal? step,
        bool noSlider
    )
        : base(node, text)
    {
        _isWhole = isWhole;
        Min = min;
        Max = max;
        Step = step;
        HasSlider = !noSlider && min.HasValue && max.HasValue;
    }

    public decimal? Min { get; }

    public decimal? Max { get; }

    public decimal? Step { get; }

    /// <summary>The window shows a slider next to the input. It needs a minimum and a maximum.</summary>
    public bool HasSlider { get; }

    public decimal SliderStep => Step ?? (_isWhole ? 1m : _defaultDecimalSliderStep);

    /// <summary>The lower end of the slider. It is only used if <see cref="HasSlider"/>.</summary>
    public double SliderMinimum => (double)(Min ?? 0m);

    public double SliderMaximum => (double)(Max ?? 1m);

    /// <summary>
    /// The position of the slider. An empty input puts it on the minimum. The slider is a double, never null, because a binding with a
    /// null value would write null into the field when the slider is moved to 0.
    /// </summary>
    public double SliderValue
    {
        get => (double)(Value ?? (Min ?? 0m));
        set => Value = (decimal)value;
    }

    /// <summary>The text of the input, as the user typed it.</summary>
    public string InputText
    {
        get => _inputText;
        set
        {
            if (Set(ref _inputText, value ?? string.Empty))
            {
                Raise(nameof(Value), nameof(SliderValue));
                Refresh();
            }
        }
    }

    /// <summary>The number of the input, or <c>null</c> if the input is empty or not a number. The slider uses it.</summary>
    public decimal? Value
    {
        get => Parse(out decimal? number) ? number : null;
        set => InputText = value.HasValue ? Format(value.Value) : string.Empty;
    }

    protected override string InputSignature => _inputText;

    public static NumberFieldViewModel ForInteger(IntegerFieldNode node, UiText text) =>
        new(node, text, true, node.Min, node.Max, node.Step, node.NoSlider);

    public static NumberFieldViewModel ForDecimal(DecimalFieldNode node, UiText text) =>
        new(node, text, false, node.Min, node.Max, node.Step, node.NoSlider);

    /// <summary>Empties the input. Only an optional field has a button for it.</summary>
    public override void Clear() => InputText = string.Empty;

    protected override InputError? FindInputProblem() =>
        Parse(out _)
            ? null
            : new InputError(_isWhole ? InputErrorCode.NotAWholeNumber : InputErrorCode.NotANumber, Key);

    protected override object? ReadValue()
    {
        if (Value is not { } number)
        {
            return null;
        }

        // Two separate returns: in one conditional expression the long would become a decimal.
        if (_isWhole)
        {
            return (long)number;
        }

        return number;
    }

    protected override void LoadInput(object? value) =>
        InputText = value switch
        {
            long whole => Format(whole),
            decimal number => Format(number),
            _ => string.Empty,
        };

    /// <summary>The user has left the field: the text shows the number the way it is saved, without separators for thousands.</summary>
    protected override void OnTouched()
    {
        if (Parse(out decimal? number) && number.HasValue)
        {
            InputText = Format(number.Value);
        }
    }

    // False if the text is no number. The number is null for an empty text.
    private bool Parse(out decimal? number)
    {
        if (_isWhole)
        {
            ParseResult<long> whole = InputParser.ParseInteger(_inputText, Texts.Culture);
            number = whole.Value;
            return whole.IsValid;
        }

        ParseResult<decimal> result = InputParser.ParseDecimal(_inputText, Texts.Culture);
        number = result.Value;
        return result.IsValid;
    }

    // Decimals keep their digits but not their trailing zeros, so 0.50 shows as 0.5.
    private string Format(decimal number) => number.ToString("0.#############################", Texts.Culture);
}
