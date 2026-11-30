using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Validation;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.Validation.ValidatorTestHelper;

namespace ExtensionConfigUi.Tests.Validation;

/// <summary>The rules for texts, checked through the label and the help text of a field and the labels of options.</summary>
[TestFixture]
public class TextRulesTests
{
    private static TextFieldNode WithLabel(LocalizedText label) => new("a", label, null, true, null, null);

    private static TextFieldNode WithHelp(LocalizedText help) => new("a", Localized("A"), help, true, null, null);

    [Test]
    public void Label_WithEnglish_IsFine()
    {
        AssertNone(Validate(WithLabel(Texts("en", "Label"))));
    }

    [Test]
    public void Label_WithEnglishAndOtherLanguages_IsFine()
    {
        AssertNone(Validate(WithLabel(Texts("en", "Label", "de", "Bezeichnung", "de-CH", "Beschriftung"))));
    }

    [Test]
    public void TextEnglishMissing_LabelWithoutAnyText_IsReported()
    {
        AssertOnly(Validate(WithLabel(LocalizedText.Empty)), ProblemCode.TextEnglishMissing, "a");
    }

    [Test]
    public void TextEnglishMissing_LabelWithOnlyAnotherLanguage_IsReported()
    {
        AssertOnly(Validate(WithLabel(Texts("de", "Bezeichnung"))), ProblemCode.TextEnglishMissing, "a");
    }

    [Test]
    public void TextEnglishMissing_EnglishWithARegionIsNotEnglish()
    {
        AssertOnly(Validate(WithLabel(Texts("en-US", "Label"))), ProblemCode.TextEnglishMissing, "a");
    }

    [Test]
    public void TextEnglishMissing_EnglishInAnotherSpelling_IsAccepted()
    {
        AssertNone(Validate(WithLabel(Texts("EN", "Label"))));
    }

    [Test]
    public void Help_NotSet_IsFine()
    {
        AssertNone(Validate(Bool("a")));
    }

    [Test]
    public void Help_SetWithEnglish_IsFine()
    {
        AssertNone(Validate(WithHelp(Texts("en", "Help"))));
    }

    [Test]
    public void TextEnglishMissing_HelpWithOnlyAnotherLanguage_IsReported()
    {
        AssertOnly(Validate(WithHelp(Texts("de", "Hilfe"))), ProblemCode.TextEnglishMissing, "a");
    }

    [Test]
    public void TextEmpty_EmptyEnglishLabel_IsReported()
    {
        AssertOnly(Validate(WithLabel(Texts("en", ""))), ProblemCode.TextEmpty, "a");
    }

    [TestCase(" ")]
    [TestCase("   ")]
    [TestCase("\t")]
    [TestCase("\n")]
    public void TextEmpty_OnlyWhitespace_IsReported(string text)
    {
        AssertOnly(Validate(WithLabel(Texts("en", text))), ProblemCode.TextEmpty, "a");
    }

    [Test]
    public void TextEmpty_EmptyTextInAnotherLanguage_IsReported()
    {
        AssertOnly(Validate(WithLabel(Texts("en", "Label", "de", ""))), ProblemCode.TextEmpty, "a");
    }

    [Test]
    public void TextEmpty_EmptyHelp_IsReported()
    {
        AssertOnly(Validate(WithHelp(Texts("en", ""))), ProblemCode.TextEmpty, "a");
    }

    [Test]
    public void TextEmpty_TwoEmptyLanguages_ReportTwoProblems()
    {
        List<ProblemCode> codes = Codes(Validate(WithLabel(Texts("en", "", "de", ""))));

        Assert.That(codes, Is.EqualTo(new List<ProblemCode> { ProblemCode.TextEmpty, ProblemCode.TextEmpty }));
    }

    [TestCase("english")]
    [TestCase("e")]
    [TestCase("en-")]
    [TestCase("en-USA")]
    public void CultureInvalid_BadLanguageKey_IsReported(string culture)
    {
        IReadOnlyList<ConfigProblem> problems = Validate(WithLabel(Texts("en", "Label", culture, "x")));

        AssertOnly(problems, ProblemCode.CultureInvalid, "a");
    }

    [Test]
    public void CultureDuplicate_SameLanguageTwice_IsReported()
    {
        AssertOnly(Validate(WithLabel(Texts("en", "A", "en", "B"))), ProblemCode.CultureDuplicate, "a");
    }

    [Test]
    public void CultureDuplicate_SameLanguageInDifferentSpelling_IsReported()
    {
        AssertOnly(
            Validate(WithLabel(Texts("en", "A", "de-AT", "B", "de_at", "C"))),
            ProblemCode.CultureDuplicate,
            "a"
        );
    }

    [Test]
    public void CultureDuplicate_DifferentLanguages_AreFine()
    {
        AssertNone(Validate(WithLabel(Texts("en", "A", "de", "B", "de-AT", "C"))));
    }

    [Test]
    public void OptionLabel_MissingEnglish_IsReportedForTheField()
    {
        var option = new ChoiceOption("fast", Texts("de", "Schnell"));
        var field = new ChoiceFieldNode("mode", Localized("Mode"), null, true, new[] { option }, null);

        AssertOnly(Validate(field), ProblemCode.TextEnglishMissing, "mode");
    }

    [Test]
    public void OptionLabel_Empty_IsReportedForTheField()
    {
        var option = new ChoiceOption("fast", Texts("en", " "));
        var field = new MultiChoiceFieldNode(
            "modes",
            Localized("Modes"),
            null,
            true,
            new[] { option },
            null,
            null,
            null,
            false
        );

        AssertOnly(Validate(field), ProblemCode.TextEmpty, "modes");
    }

    [Test]
    public void SeveralTextProblems_OfOneText_AreAllReported()
    {
        List<ProblemCode> codes = Codes(Validate(WithLabel(Texts("english", "", "english", "x"))));

        Assert.That(codes, Does.Contain(ProblemCode.CultureInvalid));
        Assert.That(codes, Does.Contain(ProblemCode.CultureDuplicate));
        Assert.That(codes, Does.Contain(ProblemCode.TextEnglishMissing));
        Assert.That(codes, Does.Contain(ProblemCode.TextEmpty));
    }
}
