using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Validation;
using NUnit.Framework;
using static ExtensionConfigUi.Tests.Model.ModelTestData;
using static ExtensionConfigUi.Tests.Validation.ValidatorTestHelper;

namespace ExtensionConfigUi.Tests.Validation;

/// <summary>The rules for the config itself and for the structure: keys, pages and groups.</summary>
[TestFixture]
public class StructureRulesTests
{
    private static PageNode Leaf(string key) => Page(key, Bool(key + "_field"));

    [Test]
    public void ValidDescription_WithPagesGroupsAndAllFieldTypes_HasNoProblems()
    {
        AssertNone(
            Validate(
                Page(
                    "folder",
                    new PageNode(
                        "a",
                        Localized("A"),
                        Localized("Sub"),
                        "Globe",
                        new Node[]
                        {
                            Bool("a1"),
                            Group("g", Bool("sw"), Integer("i", 1, 0, 5, 1), Decimal("d", 0.5m, 0m, 1m, 0.1m)),
                        }
                    ),
                    Page(
                        "b",
                        Choice("c", "x", "x", "y"),
                        MultiChoice("m", true, Strs("x"), 1, 2, "x", "y"),
                        Time("t", TimeSpan.FromHours(1)),
                        Date("da", new DateTime(2026, 1, 1)),
                        DateTimeField("dt", new DateTime(2026, 1, 1, 10, 30, 0)),
                        Duration("du", TimeSpan.FromHours(30))
                    )
                )
            )
        );
    }

    // --- Config ------------------------------------------------------------------------------------------------

    [Test]
    public void ConfigEmpty_NoNodes_IsReportedForTheConfig()
    {
        AssertOnly(Validate(), ProblemCode.ConfigEmpty, null);
    }

    [Test]
    public void ConfigEmpty_WithOneField_IsFine()
    {
        AssertNone(Validate(Bool("a")));
    }

    [Test]
    public void RootMixedContent_PageNextToField_IsReported()
    {
        AssertOnly(Validate(Leaf("p"), Bool("b")), ProblemCode.RootMixedContent, null);
    }

    [Test]
    public void RootMixedContent_PageNextToGroup_IsReported()
    {
        AssertOnly(Validate(Leaf("p"), Group("g", null, Bool("b"))), ProblemCode.RootMixedContent, null);
    }

    [Test]
    public void RootMixedContent_OnlyPages_IsFine()
    {
        AssertNone(Validate(Leaf("p"), Leaf("q")));
    }

    [Test]
    public void RootMixedContent_FieldsAndGroupsTogether_IsFine()
    {
        AssertNone(Validate(Bool("a"), Group("g", null, Bool("b"))));
    }

    [Test]
    public void ConfigTitle_IsCheckedLikeOtherTexts_WithoutAKey()
    {
        var description = new ConfigDescription(
            "anna",
            "demo",
            Texts("de", "Titel"),
            Version("1.0.0"),
            null,
            new Node[] { Bool("a") }
        );

        AssertOnly(Validate(description), ProblemCode.TextEnglishMissing, null);
    }

    [Test]
    public void ConfigTitle_NotSet_IsFine()
    {
        AssertNone(Validate(Bool("a")));
    }

    // --- Keys --------------------------------------------------------------------------------------------------

    [Test]
    public void KeyDuplicate_TwoFieldsWithTheSameKey_IsReportedOnce()
    {
        AssertOnly(Validate(Bool("same"), Bool("same")), ProblemCode.KeyDuplicate, "same");
    }

    [Test]
    public void KeyDuplicate_ThreeFieldsWithTheSameKey_IsStillReportedOnce()
    {
        AssertOnly(Validate(Bool("same"), Bool("same"), Bool("same")), ProblemCode.KeyDuplicate, "same");
    }

    [Test]
    public void KeyDuplicate_TwoDifferentDuplicates_AreReportedSeparately()
    {
        List<ProblemCode> codes = Codes(Validate(Bool("a"), Bool("b"), Bool("a"), Bool("b")));

        Assert.That(codes, Has.Count.EqualTo(2));
        Assert.That(codes, Has.All.EqualTo(ProblemCode.KeyDuplicate));
    }

    [Test]
    public void KeyDuplicate_PageAndFieldWithTheSameKey_IsReported()
    {
        AssertOnly(Validate(Page("same", Bool("same"))), ProblemCode.KeyDuplicate, "same");
    }

    [Test]
    public void KeyDuplicate_GroupSwitchAndFieldWithTheSameKey_IsReported()
    {
        AssertOnly(Validate(Group("g", Bool("same"), Bool("same"))), ProblemCode.KeyDuplicate, "same");
    }

    [Test]
    public void KeyDuplicate_InDifferentGroupsAndPages_IsReported()
    {
        AssertOnly(
            Validate(Page("p", Group("g1", null, Bool("same")), Group("g2", null, Bool("same")))),
            ProblemCode.KeyDuplicate,
            "same"
        );
    }

    [Test]
    public void KeyDuplicate_KeysThatDifferOnlyInCase_AreNotDuplicates()
    {
        // The builder only allows lowercase keys, but the validator compares exactly and does not guess.
        AssertNone(Validate(Bool("a"), Bool("A")));
    }

    [Test]
    public void KeyDuplicate_UniqueKeys_AreFine()
    {
        AssertNone(Validate(Bool("a"), Bool("b"), Group("g", Bool("sw"), Bool("c"))));
    }

    // --- Pages -------------------------------------------------------------------------------------------------

    [Test]
    public void PageDepthExceeded_ThreeLevels_IsReportedForTheThirdPage()
    {
        PageNode third = Leaf("c");
        PageNode second = Page("b", third);
        PageNode first = Page("a", second);

        AssertOnly(Validate(first), ProblemCode.PageDepthExceeded, "c");
    }

    [Test]
    public void PageDepthExceeded_TwoLevels_IsFine()
    {
        AssertNone(Validate(Page("a", Leaf("b"))));
    }

    [Test]
    public void PageDepthExceeded_FourLevels_IsReportedForEveryTooDeepPage()
    {
        PageNode fourth = Leaf("d");
        PageNode third = Page("c", fourth);
        PageNode second = Page("b", third);

        List<ProblemCode> codes = Codes(Validate(Page("a", second)));

        Assert.That(
            codes,
            Is.EqualTo(new List<ProblemCode> { ProblemCode.PageDepthExceeded, ProblemCode.PageDepthExceeded })
        );
    }

    [Test]
    public void PageMixedContent_PagesAndFields_IsReported()
    {
        AssertOnly(Validate(Page("a", Leaf("b"), Bool("c"))), ProblemCode.PageMixedContent, "a");
    }

    [Test]
    public void PageMixedContent_PagesAndGroups_IsReported()
    {
        AssertOnly(Validate(Page("a", Leaf("b"), Group("g", null, Bool("c")))), ProblemCode.PageMixedContent, "a");
    }

    [Test]
    public void PageMixedContent_FieldsAndGroupsOnALeafPage_IsFine()
    {
        AssertNone(Validate(Page("a", Bool("b"), Group("g", null, Bool("c")))));
    }

    [Test]
    public void PageEmpty_NoChildren_IsReported()
    {
        AssertOnly(Validate(Page("a")), ProblemCode.PageEmpty, "a");
    }

    [Test]
    public void PageEmpty_WithAChild_IsFine()
    {
        AssertNone(Validate(Leaf("a")));
    }

    [Test]
    public void SubtitleNotAllowed_OnAFirstLevelPage_IsReported()
    {
        var page = new PageNode("a", Localized("A"), Localized("Sub"), null, new Node[] { Bool("b") });

        AssertOnly(Validate(page), ProblemCode.SubtitleNotAllowed, "a");
    }

    [Test]
    public void SubtitleNotAllowed_OnAPageInsideAFolder_IsFine()
    {
        var inner = new PageNode("b", Localized("B"), Localized("Sub"), null, new Node[] { Bool("c") });

        AssertNone(Validate(Page("a", inner)));
    }

    [Test]
    public void SubtitleNotAllowed_NoSubtitle_IsFine()
    {
        AssertNone(Validate(Leaf("a")));
    }

    [Test]
    public void SubtitleNotAllowed_OnAThirdLevelPage_OnlyReportsTheDepth()
    {
        var third = new PageNode("c", Localized("C"), Localized("Sub"), null, new Node[] { Bool("d") });

        AssertOnly(Validate(Page("a", Page("b", third))), ProblemCode.PageDepthExceeded, "c");
    }

    [Test]
    public void PageTitle_MissingEnglish_IsReportedForThePage()
    {
        var page = new PageNode("a", Texts("de", "Seite"), null, null, new Node[] { Bool("b") });

        AssertOnly(Validate(page), ProblemCode.TextEnglishMissing, "a");
    }

    [Test]
    public void PageSubtitle_IsCheckedLikeOtherTexts()
    {
        var inner = new PageNode("b", Localized("B"), Texts("en", "  "), null, new Node[] { Bool("c") });

        AssertOnly(Validate(Page("a", inner)), ProblemCode.TextEmpty, "b");
    }

    // --- Groups ------------------------------------------------------------------------------------------------

    [Test]
    public void GroupEmpty_NoFields_IsReported()
    {
        AssertOnly(Validate(Group("g", null)), ProblemCode.GroupEmpty, "g");
    }

    [Test]
    public void GroupEmpty_OnlyASwitch_IsStillReported()
    {
        AssertOnly(Validate(Group("g", Bool("sw"))), ProblemCode.GroupEmpty, "g");
    }

    [Test]
    public void GroupEmpty_WithAField_IsFine()
    {
        AssertNone(Validate(Group("g", null, Bool("a"))));
    }

    [Test]
    public void GroupTitle_MissingEnglish_IsReportedOnce_NotAgainForTheSwitch()
    {
        var swtch = new BoolFieldNode("sw", Texts("de", "Titel"), null, false, false);
        var group = new GroupNode("g", Texts("de", "Titel"), null, false, swtch, new FieldNode[] { Bool("a") });

        AssertOnly(Validate(group), ProblemCode.TextEnglishMissing, "g");
    }

    [Test]
    public void GroupHelp_IsCheckedLikeOtherTexts()
    {
        var group = new GroupNode(
            "g",
            Localized("G"),
            Texts("english", "x"),
            false,
            null,
            new FieldNode[] { Bool("a") }
        );

        List<ProblemCode> codes = Codes(Validate(group));

        Assert.That(codes, Does.Contain(ProblemCode.CultureInvalid));
        Assert.That(codes, Does.Contain(ProblemCode.TextEnglishMissing));
    }

    // --- Order and null checks ----------------------------------------------------------------------------------

    [Test]
    public void Problems_AreReportedForTheConfigFirstThenInDefinitionOrder()
    {
        var first = new GroupNode("g1", Localized("G1"), null, false, null, Array.Empty<FieldNode>());
        var second = new GroupNode("g2", Localized("G2"), null, false, null, Array.Empty<FieldNode>());
        var description = new ConfigDescription(
            "anna",
            "demo",
            Texts("de", "Titel"),
            Version("1.0.0"),
            null,
            new Node[] { first, second, Bool("g1") }
        );

        IReadOnlyList<ConfigProblem> problems = Validate(description);

        Assert.That(problems[0].Code, Is.EqualTo(ProblemCode.TextEnglishMissing));
        Assert.That(problems[0].Key, Is.Null);
        Assert.That(problems[1].Code, Is.EqualTo(ProblemCode.KeyDuplicate));
        Assert.That(problems[2].Code, Is.EqualTo(ProblemCode.GroupEmpty));
        Assert.That(problems[2].Key, Is.EqualTo("g1"));
        Assert.That(problems[3].Key, Is.EqualTo("g2"));
    }

    [Test]
    public void Validate_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => DescriptionValidator.Validate(null!));
        Assert.Throws<ArgumentNullException>(() => DescriptionValidator.Validate(Description(Bool("a")), null!));
    }
}
