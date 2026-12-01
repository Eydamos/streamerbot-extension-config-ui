namespace ExtensionConfigUi.Validation.Input.Errors;

/// <summary>What is wrong with the input of a field. <see cref="InputErrorText"/> turns it into a text for the user.</summary>
internal enum InputErrorCode
{
    /// <summary>A required field is empty.</summary>
    Required,

    /// <summary>A time was typed, but no day was chosen.</summary>
    MissingDate,

    /// <summary>The text is not a number.</summary>
    NotANumber,

    /// <summary>The text is not a whole number.</summary>
    NotAWholeNumber,

    /// <summary>The value is below the minimum. The argument is the minimum.</summary>
    BelowMin,

    /// <summary>The value is above the maximum. The argument is the maximum.</summary>
    AboveMax,

    /// <summary>The value is outside the range and the field has both limits. The arguments are the minimum and the maximum.</summary>
    OutOfRange,

    /// <summary>The value is not a whole number of steps from the start. The arguments are the step and the start.</summary>
    NotOnStep,

    /// <summary>The value is not one of the options.</summary>
    NotAnOption,

    /// <summary>Fewer options are chosen than the minimum. The argument is the minimum.</summary>
    TooFewSelected,

    /// <summary>More options are chosen than the maximum. The argument is the maximum.</summary>
    TooManySelected,
}
