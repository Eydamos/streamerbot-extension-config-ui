using System;
using System.Globalization;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Validation.Input.Errors;
using ExtensionConfigUi.Validation.Input.Parsing;

namespace ExtensionConfigUi.ViewModels.Fields.Numbers;

/// <summary>
/// A whole number or a decimal number. The user types text, which is read strictly in the language of the user. A text
/// that is no number is kept as it is, so the window can show it and its error. Both kinds of numbers share this class: they
/// differ only in <see cref="Kind"/>, which holds the parser and the type of the value.
/// </summary>
internal sealed class NumberFieldViewModel : FieldViewModel
{
    private static readonly Kind _whole = new WholeKind();
    private static readonly Kind _decimal = new DecimalKind();

    private readonly Kind _kind;
    private string _inputText = string.Empty;

    // The number of the text, parsed once when the text changes. It is null for an empty text and for a text that is no number.
    private decimal? _number;
    private bool _isNumber = true;

    private NumberFieldViewModel(
        FieldNode node,
        UiLocalizer localizer,
        Kind kind,
        decimal? min,
        decimal? max,
        decimal? step,
        bool noSlider
    )
        : base(node, localizer)
    {
        _kind = kind;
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

    public decimal SliderStep => Step ?? _kind.DefaultSliderStep;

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
                _isNumber = _kind.TryParse(_inputText, Localizer.Culture, out _number);
                Raise(nameof(Value), nameof(SliderValue));
                Refresh();
            }
        }
    }

    /// <summary>The number of the input, or <c>null</c> if the input is empty or not a number. The slider uses it.</summary>
    public decimal? Value
    {
        get => _number;
        set => InputText = value.HasValue ? Format(value.Value) : string.Empty;
    }

    protected override string InputSignature => _inputText;

    public static NumberFieldViewModel ForInteger(IntegerFieldNode node, UiLocalizer localizer) =>
        new(node, localizer, _whole, node.Min, node.Max, node.Step, node.NoSlider);

    public static NumberFieldViewModel ForDecimal(DecimalFieldNode node, UiLocalizer localizer) =>
        new(node, localizer, _decimal, node.Min, node.Max, node.Step, node.NoSlider);

    /// <summary>Empties the input. Only an optional field has a button for it.</summary>
    public override void Clear() => InputText = string.Empty;

    protected override InputError? FindInputProblem() => _isNumber ? null : new InputError(_kind.NotANumberCode, Key);

    protected override object? ReadValue() => _number is { } number ? _kind.ToValue(number) : null;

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
        if (_number is { } number)
        {
            InputText = Format(number);
        }
    }

    // Decimals keep their digits but not their trailing zeros, so 0.50 shows as 0.5.
    private string Format(decimal number) => number.ToString("0.#############################", Localizer.Culture);

    /// <summary>What differs between whole numbers and decimal numbers: the parser and the type of the value.</summary>
    private abstract class Kind
    {
        /// <summary>
        /// The step of the slider if the author set none (a step that only the controls use, the rules check only a step
        /// that the author set).
        /// </summary>
        public abstract decimal DefaultSliderStep { get; }

        public abstract InputErrorCode NotANumberCode { get; }

        /// <summary>False if the text is no number. The number is <c>null</c> for an empty text.</summary>
        public abstract bool TryParse(string text, CultureInfo culture, out decimal? number);

        /// <summary>The value in the type of <c>ConfigValues</c>.</summary>
        public abstract object ToValue(decimal number);
    }

    private sealed class WholeKind : Kind
    {
        public override decimal DefaultSliderStep => 1m;

        public override InputErrorCode NotANumberCode => InputErrorCode.NotAWholeNumber;

        public override bool TryParse(string text, CultureInfo culture, out decimal? number)
        {
            ParseResult<long> result = InputParser.ParseInteger(text, culture);
            number = result.Value;
            return result.IsValid;
        }

        public override object ToValue(decimal number) => (long)number;
    }

    private sealed class DecimalKind : Kind
    {
        public override decimal DefaultSliderStep => 0.05m;

        public override InputErrorCode NotANumberCode => InputErrorCode.NotANumber;

        public override bool TryParse(string text, CultureInfo culture, out decimal? number)
        {
            ParseResult<decimal> result = InputParser.ParseDecimal(text, culture);
            number = result.Value;
            return result.IsValid;
        }

        public override object ToValue(decimal number) => number;
    }
}
