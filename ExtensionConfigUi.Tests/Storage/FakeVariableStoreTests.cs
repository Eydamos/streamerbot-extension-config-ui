using System;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Storage;

[TestFixture]
public class FakeVariableStoreTests
{
    private static readonly string[] _recordedLog = { "set:a", "get:a", "unset:a", "get:a" };
    private static readonly string[] _written = { "a" };
    private static readonly string[] _failedLog = { "get:g", "set:s", "unset:u" };
    private static readonly string[] _messages = { "one" };

    [Test]
    public void SetGetUnset_AreRecordedInOrder()
    {
        var store = new FakeVariableStore();

        store.Set("a", "1");
        string? read = store.Get("a");
        store.Unset("a");

        Assert.That(read, Is.EqualTo("1"));
        Assert.That(store.Get("a"), Is.Null);
        Assert.That(store.Log, Is.EqualTo(_recordedLog));
        Assert.That(store.Writes(), Is.EqualTo(_written));
    }

    [Test]
    public void WithAndPeek_DoNotLog()
    {
        FakeVariableStore store = new FakeVariableStore().With("a", "1");

        Assert.That(store.Peek("a"), Is.EqualTo("1"));
        Assert.That(store.Peek("b"), Is.Null);
        Assert.That(store.Log, Is.Empty);
    }

    [Test]
    public void EmptyValue_IsReadAsNull()
    {
        Assert.That(new FakeVariableStore().With("a", "").Get("a"), Is.Null);
    }

    [Test]
    public void FailingAccesses_Throw()
    {
        FakeVariableStore store = new FakeVariableStore().FailGet("g").FailSet("s").FailUnset("u");

        Assert.Throws<InvalidOperationException>(() => store.Get("g"));
        Assert.Throws<InvalidOperationException>(() => store.Set("s", "x"));
        Assert.Throws<InvalidOperationException>(() => store.Unset("u"));
        Assert.That(store.Log, Is.EqualTo(_failedLog));
    }

    [Test]
    public void FailLog_MakesTheLogThrow()
    {
        FakeVariableStore store = new FakeVariableStore().FailLog();

        Assert.Throws<InvalidOperationException>(() => store.LogWarn("one"));
        Assert.That(store.Warnings, Is.Empty);
    }

    [Test]
    public void LogWarn_CollectsTheMessages()
    {
        var store = new FakeVariableStore();

        store.LogWarn("one");

        Assert.That(store.Warnings, Is.EqualTo(_messages));
    }
}
