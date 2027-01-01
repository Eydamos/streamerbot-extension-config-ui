using System.Collections.Generic;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.Validation.ValidatorTestHelper;

namespace ExtensionConfigUi.Tests.Validation;

/// <summary>The rules for text defaults, multiline text, ranges and steps of numbers.</summary>
[TestFixture]
public class NumberAndTextRulesTests
{
    private static TextFieldNode TextWith(string? defaultValue, int? lines = null) =>
        new("a", Localized("A"), null, true, defaultValue, lines);

    // --- Text --------------------------------------------------------------------------------------------------

    [TestCase(null)]
    [TestCase("Hello")]
    [TestCase("a")]
    public void TextDefault_NullOrWithContent_IsFine(string? value)
    {
        AssertNone(Validate(TextWith(value)));
    }

    [TestCase("")]
    [TestCase(" ")]
    [TestCase("   ")]
    [TestCase("\t")]
    public void TextDefaultEmpty_EmptyOrOnlySpaces_IsReported(string value)
    {
        AssertOnly(Validate(TextWith(value)), ProblemCode.TextDefaultEmpty, "a");
    }

    [Test]
    public void MultilineInvalid_NullAndTwoOrMoreLines_AreFine()
    {
        AssertNone(Validate(TextWith(null, null)));
        AssertNone(Validate(TextWith(null, 2)));
        AssertNone(Validate(TextWith(null, 4)));
    }

    [TestCase(1)]
    [TestCase(0)]
    [TestCase(-1)]
    public void MultilineInvalid_LessThanTwoLines_IsReported(int lines)
    {
        AssertOnly(Validate(TextWith(null, lines)), ProblemCode.MultilineInvalid, "a");
    }

    // --- Range -------------------------------------------------------------------------------------------------

    [Test]
    public void RangeInvalid_MinGreaterThanMax_IsReported()
    {
        AssertOnly(Validate(Integer("n", min: 5, max: 4)), ProblemCode.RangeInvalid, "n");
        AssertOnly(Validate(Decimal("d", min: 0.5m, max: 0.4m)), ProblemCode.RangeInvalid, "d");
    }

    [Test]
    public void RangeInvalid_MinEqualToMax_IsFine()
    {
        AssertNone(Validate(Integer("n", min: 5, max: 5)));
    }

    [Test]
    public void RangeInvalid_OnlyOneBound_IsFine()
    {
        AssertNone(Validate(Integer("n", min: 5)));
        AssertNone(Validate(Integer("n", max: 5)));
    }

    [Test]
    public void DefaultOutOfRange_BelowMin_IsReported()
    {
        AssertOnly(Validate(Integer("n", defaultValue: 1, min: 2, max: 10)), ProblemCode.DefaultOutOfRange, "n");
    }

    [Test]
    public void DefaultOutOfRange_AboveMax_IsReported()
    {
        AssertOnly(Validate(Integer("n", defaultValue: 11, min: 2, max: 10)), ProblemCode.DefaultOutOfRange, "n");
    }

    [Test]
    public void DefaultOutOfRange_ExactlyOnTheBounds_IsFine()
    {
        AssertNone(Validate(Integer("n", defaultValue: 2, min: 2, max: 10)));
        AssertNone(Validate(Integer("n", defaultValue: 10, min: 2, max: 10)));
    }

    [Test]
    public void DefaultOutOfRange_OnlyMin_OnlyMax_AndNegativeNumbers()
    {
        AssertOnly(Validate(Integer("n", defaultValue: -1, min: 0)), ProblemCode.DefaultOutOfRange, "n");
        AssertOnly(Validate(Integer("n", defaultValue: 6, max: 5)), ProblemCode.DefaultOutOfRange, "n");
        AssertNone(Validate(Integer("n", defaultValue: -5, min: -10, max: -1)));
    }

    [Test]
    public void DefaultOutOfRange_Decimal_IsReported()
    {
        AssertOnly(Validate(Decimal("d", defaultValue: 1.5m, min: 0m, max: 1m)), ProblemCode.DefaultOutOfRange, "d");
    }

    [Test]
    public void DefaultOutOfRange_WhenTheRangeIsInvalidToo_BothAreReported()
    {
        List<ProblemCode> codes = Codes(Validate(Integer("n", defaultValue: 7, min: 9, max: 5)));

        Assert.That(codes, Does.Contain(ProblemCode.RangeInvalid));
        Assert.That(codes, Does.Contain(ProblemCode.DefaultOutOfRange));
    }

    // --- Step --------------------------------------------------------------------------------------------------

    [TestCase(0L)]
    [TestCase(-1L)]
    public void StepInvalid_ZeroOrNegative_IsReported(long step)
    {
        AssertOnly(Validate(Integer("n", step: step)), ProblemCode.StepInvalid, "n");
    }

    [Test]
    public void StepInvalid_DecimalZeroOrNegative_IsReported()
    {
        AssertOnly(Validate(Decimal("d", step: 0m)), ProblemCode.StepInvalid, "d");
        AssertOnly(Validate(Decimal("d", step: -0.1m)), ProblemCode.StepInvalid, "d");
    }

    [Test]
    public void StepInvalid_PositiveStep_IsFine()
    {
        AssertNone(Validate(Integer("n", step: 1)));
        AssertNone(Validate(Decimal("d", step: 0.01m)));
    }

    [Test]
    public void StepInvalid_InvalidStep_DoesNotAlsoReportTheGrid()
    {
        AssertOnly(Validate(Integer("n", defaultValue: 3, step: 0)), ProblemCode.StepInvalid, "n");
    }

    [Test]
    public void DefaultOffStepGrid_NotOnTheGridFromMin_IsReported()
    {
        AssertOnly(Validate(Integer("n", defaultValue: 12, min: 0, step: 5)), ProblemCode.DefaultOffStepGrid, "n");
    }

    [Test]
    public void DefaultOffStepGrid_OnTheGridFromMin_IsFine()
    {
        AssertNone(Validate(Integer("n", defaultValue: 10, min: 0, step: 5)));
        AssertNone(Validate(Integer("n", defaultValue: 12, min: 2, step: 5)));
    }

    [Test]
    public void DefaultOffStepGrid_WithoutMin_CountsFromZero()
    {
        AssertOnly(Validate(Integer("n", defaultValue: 12, step: 5)), ProblemCode.DefaultOffStepGrid, "n");
        AssertNone(Validate(Integer("n", defaultValue: 10, step: 5)));
        AssertNone(Validate(Integer("n", defaultValue: -5, step: 5)));
    }

    [Test]
    public void DefaultOffStepGrid_NegativeMin_CountsFromMin()
    {
        AssertNone(Validate(Integer("n", defaultValue: -7, min: -10, step: 3)));
        AssertOnly(Validate(Integer("n", defaultValue: -6, min: -10, step: 3)), ProblemCode.DefaultOffStepGrid, "n");
    }

    [Test]
    public void DefaultOffStepGrid_NoDefaultOrNoStep_IsFine()
    {
        AssertNone(Validate(Integer("n", step: 5)));
        AssertNone(Validate(Integer("n", defaultValue: 3)));
    }

    [Test]
    public void DefaultOffStepGrid_Decimal_IsExact()
    {
        AssertNone(Validate(Decimal("d", defaultValue: 0.5m, min: 0m, max: 1m, step: 0.1m)));
        AssertNone(Validate(Decimal("d", defaultValue: 0.3m, min: 0m, step: 0.1m)));
        AssertOnly(
            Validate(Decimal("d", defaultValue: 0.55m, min: 0m, step: 0.1m)),
            ProblemCode.DefaultOffStepGrid,
            "d"
        );
    }

    [Test]
    public void DefaultOffStepGrid_ExtremeLongValues_DoNotOverflow()
    {
        AssertNone(Validate(Integer("n", defaultValue: long.MaxValue, min: long.MinValue, step: 1)));
    }
}
