using System;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.ViewModels.Form;

[TestFixture]
public class TitleCaseTests
{
    [TestCase("subathon_timer", "Subathon Timer")]
    [TestCase("demo", "Demo")]
    [TestCase("a_b_c", "A B C")]
    [TestCase("already_Title", "Already Title")]
    [TestCase("double__underscore", "Double Underscore")]
    [TestCase("_leading", "Leading")]
    [TestCase("", "")]
    public void FromName_MakesWordsOfTheName(string name, string expected)
    {
        Assert.That(TitleCase.FromName(name), Is.EqualTo(expected));
    }

    [Test]
    public void FromName_DoesNotDependOnTheCulture()
    {
        System.Globalization.CultureInfo before = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");

            Assert.That(TitleCase.FromName("info_icon"), Is.EqualTo("Info Icon"));
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = before;
        }
    }

    [Test]
    public void FromName_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => TitleCase.FromName(null!));
    }
}
