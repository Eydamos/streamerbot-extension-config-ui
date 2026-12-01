using System;
using System.Collections.Generic;
using System.Reflection;
using ExtensionConfigUi.Internal;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Consumer;

/// <summary>
/// Authors reference only ExtensionConfigUi.dll in the Streamer.bot inline editor. That only works while the public API
/// uses nothing but mscorlib types and its own types.
/// </summary>
[TestFixture]
public class ReferenceFreeApiTests
{
    [Test]
    public void PublicApi_UsesOnlyMscorlibAndOwnTypes()
    {
        Assembly library = typeof(Guard).Assembly;

        List<string> violations = ReferenceFreeApi.Find(library);

        Assert.That(violations, Is.Empty, string.Join(Environment.NewLine, violations));
    }

    // Controls for the checker itself: it has to find leaks, otherwise the test above proves nothing.

    [Test]
    public void Checker_FindsReturnTypeFromAnotherAssembly()
    {
        Assert.That(ReferenceFreeApi.Find(typeof(LeakyReturn)), Has.Some.Contain("System.Uri"));
    }

    [Test]
    public void Checker_FindsGenericArgumentFromAnotherAssembly()
    {
        Assert.That(
            ReferenceFreeApi.Find(typeof(LeakyGeneric)),
            Has.Some.Contain("System.Collections.Generic.SortedDictionary")
        );
    }

    [Test]
    public void Checker_FindsParameterFieldEventAndBaseTypeFromAnotherAssembly()
    {
        List<string> violations = ReferenceFreeApi.Find(typeof(LeakyMembers));

        Assert.That(violations, Has.Some.Contain("(parameter"));
        Assert.That(violations, Has.Some.Contain("(field)"));
        Assert.That(violations, Has.Some.Contain("(event)"));
        Assert.That(violations, Has.Some.Contain("(base type)"));
    }

    [Test]
    public void Checker_AcceptsTheCphTypeOfTheHostButNoOtherHostType()
    {
        Assert.That(ReferenceFreeApi.Find(typeof(TakesCph)), Is.Empty);
        Assert.That(ReferenceFreeApi.Find(typeof(TakesOtherHostType)), Has.Some.Contain("Newtonsoft.Json"));
    }

    [Test]
    public void Checker_AcceptsMscorlibTypesInArraysAndGenerics()
    {
        Assert.That(ReferenceFreeApi.Find(typeof(CleanApi)), Is.Empty);
    }

    [Test]
    public void Checker_HandlesGenericConstraintsThatPointBackToTheParameter()
    {
        // where T : Recursive<T> leads from the parameter to itself, the checker must not loop forever.
        Assert.That(ReferenceFreeApi.Find(typeof(Recursive<>)), Is.Empty);
    }

    // The test classes live in the test assembly, so only their System.* members count as leaks. Their members are
    // instance members on purpose: the checker has to find them there, and the analyzer rules for them do not matter.
#pragma warning disable CA1822, CA1051
    public class LeakyReturn
    {
        public Uri Get() => new Uri("http://localhost");
    }

    public class LeakyGeneric
    {
        public IReadOnlyList<SortedDictionary<string, int>> Get() => new List<SortedDictionary<string, int>>();
    }

    public class LeakyMembers : System.ComponentModel.Component
    {
        public Uri? Address;

        public event System.ComponentModel.CancelEventHandler? Canceled;

        public void Use(Uri uri) => Canceled?.Invoke(this, new System.ComponentModel.CancelEventArgs());
    }

    public class TakesCph
    {
        public void Use(Streamer.bot.Plugin.Interface.IInlineInvokeProxy cph) => _ = cph;
    }

    public class TakesOtherHostType
    {
        public void Use(Streamer.bot.Plugin.Interface.IInlineInvokeProxy cph, Newtonsoft.Json.Linq.JObject other) =>
            _ = (cph, other);
    }

    public class CleanApi
    {
        public string[] Names { get; } = Array.Empty<string>();

        public IReadOnlyList<Action<string>> Actions() => new List<Action<string>>();

        public int? Count(ref int value) => value;
    }
#pragma warning restore CA1822, CA1051

    public abstract class Recursive<T>
        where T : Recursive<T> { }
}
