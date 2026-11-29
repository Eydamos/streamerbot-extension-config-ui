namespace ExtensionConfigUi.Validation;

/// <summary>
/// Identifies a rule that a config description can break. Tests assert the code and the key, never the message text.
/// Not part of the public API (see the implementation plan for 01-a).
/// </summary>
internal enum ProblemCode
{
    // Identity and naming. The first five are thrown by the builder methods as soon as they are called.
    AuthorInvalid,
    NameInvalid,
    NameReservedSuffix,
    KeyInvalid,
    IdentifierTooLong,

    // Checked by Build().
    VersionInvalid,
    RequiredLibraryInvalid,
    SetTwice,
    KeyDuplicate,

    // Texts and cultures.
    TextEnglishMissing,
    TextEmpty,
    TextDefaultEmpty,
    CultureInvalid,
    CultureDuplicate,

    // Structure.
    ConfigEmpty,
    PageDepthExceeded,
    PageMixedContent,
    RootMixedContent,
    SubtitleNotAllowed,
    PageEmpty,
    GroupEmpty,

    // Choices.
    OptionsMissing,
    OptionValueInvalid,
    OptionValueDuplicate,
    DefaultNotAnOption,
    SelectionRangeInvalid,
    SelectionDefaultDuplicate,
    SelectionMinZeroOnRequired,
    SelectionDefaultOutOfRange,

    // Numbers, times and durations.
    RangeInvalid,
    StepInvalid,
    DefaultOutOfRange,
    DefaultOffStepGrid,
    MultilineInvalid,
    TimeNotMinutePrecise,
    TimeOutOfDay,
    DurationNegative,
}
