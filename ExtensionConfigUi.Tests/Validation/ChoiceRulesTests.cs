using System;
using System.Collections.Generic;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.Validation.ValidatorTestHelper;

namespace ExtensionConfigUi.Tests.Validation;

/// <summary>The rules for choices and multi choices: options, defaults and the number of chosen options.</summary>
[TestFixture]
public class ChoiceRulesTests
{
    private static ChoiceFieldNode ChoiceWith(params string[] values) => Choice("c", null, values);

    // --- Options -----------------------------------------------------------------------------------------------

    [Test]
    public void OptionsMissing_NoOptions_IsReported_ForBothKinds()
    {
        AssertOnly(Validate(ChoiceWith()), ProblemCode.OptionsMissing, "c");
        AssertOnly(Validate(MultiChoice("m", false, null, null, null)), ProblemCode.OptionsMissing, "m");
    }

    [Test]
    public void OptionsMissing_WithOneOption_IsFine()
    {
        AssertNone(Validate(ChoiceWith("a")));
    }

    [TestCase("")]
    [TestCase(" a")]
    [TestCase("a ")]
    [TestCase(" ")]
    [TestCase("\ta")]
    public void OptionValueInvalid_EmptyOrSpaceAtTheEdge_IsReported(string value)
    {
        // The label has its own text, an empty value should not also make the label empty.
        var option = new ChoiceOption(value, Localized("Label"));
        var field = new ChoiceFieldNode("c", Localized("C"), null, true, new List<ChoiceOption> { option }, null);

        AssertOnly(Validate(field), ProblemCode.OptionValueInvalid, "c");
    }

    [TestCase("a")]
    [TestCase("a b")]
    [TestCase("Fast Mode")]
    [TestCase("a-b_c.d")]
    public void OptionValueInvalid_SpacesInTheMiddle_AreFine(string value)
    {
        AssertNone(Validate(ChoiceWith(value)));
    }

    [Test]
    public void OptionValueDuplicate_SameValueTwice_IsReportedOnce()
    {
        AssertOnly(Validate(ChoiceWith("a", "a")), ProblemCode.OptionValueDuplicate, "c");
    }

    [Test]
    public void OptionValueDuplicate_SameValueThreeTimes_IsStillReportedOnce()
    {
        AssertOnly(Validate(ChoiceWith("a", "a", "a")), ProblemCode.OptionValueDuplicate, "c");
    }

    [Test]
    public void OptionValueDuplicate_ComparesExactly_SoCaseCounts()
    {
        AssertNone(Validate(ChoiceWith("a", "A")));
    }

    [Test]
    public void OptionValueDuplicate_InAMultiChoice_IsReported()
    {
        AssertOnly(
            Validate(MultiChoice("m", false, null, null, null, "x", "x")),
            ProblemCode.OptionValueDuplicate,
            "m"
        );
    }

    // --- Choice default ----------------------------------------------------------------------------------------

    [Test]
    public void DefaultNotAnOption_UnknownDefault_IsReported()
    {
        AssertOnly(Validate(Choice("c", "z", "a", "b")), ProblemCode.DefaultNotAnOption, "c");
    }

    [Test]
    public void DefaultNotAnOption_DefaultIsAnOption_OrNull_IsFine()
    {
        AssertNone(Validate(Choice("c", "b", "a", "b")));
        AssertNone(Validate(Choice("c", null, "a", "b")));
    }

    [Test]
    public void DefaultNotAnOption_ComparesExactly()
    {
        AssertOnly(Validate(Choice("c", "A", "a")), ProblemCode.DefaultNotAnOption, "c");
    }

    // --- MultiChoice default -----------------------------------------------------------------------------------

    [Test]
    public void DefaultNotAnOption_MultiChoiceWithAnUnknownValue_IsReportedForEachUnknownValue()
    {
        List<ProblemCode> codes = Codes(Validate(MultiChoice("m", false, Strs("a", "x", "y"), null, null, "a", "b")));

        Assert.That(
            codes,
            Is.EqualTo(new List<ProblemCode> { ProblemCode.DefaultNotAnOption, ProblemCode.DefaultNotAnOption })
        );
    }

    [Test]
    public void DefaultNotAnOption_MultiChoiceWithOnlyKnownValues_IsFine()
    {
        AssertNone(Validate(MultiChoice("m", false, Strs("a", "b"), null, null, "a", "b")));
    }

    [Test]
    public void SelectionDefaultDuplicate_ValueListedTwice_IsReported()
    {
        AssertOnly(
            Validate(MultiChoice("m", false, Strs("a", "a"), null, null, "a", "b")),
            ProblemCode.SelectionDefaultDuplicate,
            "m"
        );
    }

    [Test]
    public void SelectionDefaultDuplicate_DistinctValues_AreFine()
    {
        AssertNone(Validate(MultiChoice("m", false, Strs("a", "b"), null, null, "a", "b")));
    }

    // --- Selection limits --------------------------------------------------------------------------------------

    [Test]
    public void SelectionRangeInvalid_NegativeMinOrMax_IsReported()
    {
        AssertOnly(Validate(MultiChoice("m", false, null, -1, null, "a")), ProblemCode.SelectionRangeInvalid, "m");
        AssertOnly(Validate(MultiChoice("m", false, null, null, -1, "a")), ProblemCode.SelectionRangeInvalid, "m");
    }

    [Test]
    public void SelectionRangeInvalid_MinGreaterThanMax_IsReported()
    {
        AssertOnly(Validate(MultiChoice("m", false, null, 2, 1, "a", "b")), ProblemCode.SelectionRangeInvalid, "m");
    }

    [Test]
    public void SelectionRangeInvalid_MinEqualToMax_IsFine()
    {
        AssertNone(Validate(MultiChoice("m", false, null, 2, 2, "a", "b")));
    }

    [Test]
    public void SelectionRangeInvalid_MinGreaterThanTheNumberOfOptions_IsReported()
    {
        AssertOnly(Validate(MultiChoice("m", false, null, 3, null, "a", "b")), ProblemCode.SelectionRangeInvalid, "m");
    }

    [Test]
    public void SelectionRangeInvalid_MaxGreaterThanTheNumberOfOptions_IsReported()
    {
        AssertOnly(Validate(MultiChoice("m", false, null, null, 3, "a", "b")), ProblemCode.SelectionRangeInvalid, "m");
    }

    [Test]
    public void SelectionRangeInvalid_LimitsEqualToTheNumberOfOptions_AreFine()
    {
        AssertNone(Validate(MultiChoice("m", false, null, 2, 2, "a", "b")));
    }

    [Test]
    public void SelectionMinZeroOnRequired_RequiredWithMinZero_IsReported()
    {
        AssertOnly(Validate(MultiChoice("m", true, null, 0, null, "a")), ProblemCode.SelectionMinZeroOnRequired, "m");
    }

    [Test]
    public void SelectionMinZeroOnRequired_OptionalWithMinZero_OrRequiredWithoutMin_IsFine()
    {
        AssertNone(Validate(MultiChoice("m", false, null, 0, null, "a")));
        AssertNone(Validate(MultiChoice("m", true, null, null, null, "a")));
        AssertNone(Validate(MultiChoice("m", true, null, 1, null, "a")));
    }

    [Test]
    public void SelectionDefaultOutOfRange_FewerThanTheMinimum_IsReported()
    {
        AssertOnly(
            Validate(MultiChoice("m", false, Strs("a"), 2, null, "a", "b")),
            ProblemCode.SelectionDefaultOutOfRange,
            "m"
        );
    }

    [Test]
    public void SelectionDefaultOutOfRange_MoreThanTheMaximum_IsReported()
    {
        AssertOnly(
            Validate(MultiChoice("m", false, Strs("a", "b"), null, 1, "a", "b")),
            ProblemCode.SelectionDefaultOutOfRange,
            "m"
        );
    }

    [Test]
    public void SelectionDefaultOutOfRange_ExactlyAtTheLimits_IsFine()
    {
        AssertNone(Validate(MultiChoice("m", false, Strs("a", "b"), 2, 2, "a", "b", "c")));
    }

    [Test]
    public void SelectionDefaultOutOfRange_RequiredWithAnEmptyDefault_IsReported_BecauseTheEffectiveMinimumIsOne()
    {
        AssertOnly(
            Validate(MultiChoice("m", true, Array.Empty<string>(), null, null, "a")),
            ProblemCode.SelectionDefaultOutOfRange,
            "m"
        );
    }

    [Test]
    public void SelectionDefaultOutOfRange_OptionalWithAnEmptyDefault_IsFine()
    {
        AssertNone(Validate(MultiChoice("m", false, Array.Empty<string>(), null, null, "a")));
    }

    [Test]
    public void SelectionDefaultOutOfRange_NoDefault_IsNeverChecked()
    {
        AssertNone(Validate(MultiChoice("m", true, null, 2, 3, "a", "b", "c")));
    }
}
