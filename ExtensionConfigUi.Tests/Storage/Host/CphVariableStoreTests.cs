using System;
using ExtensionConfigUi.Storage.Host;
using NUnit.Framework;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Tests.Storage.Host;

[TestFixture]
public class CphVariableStoreTests
{
    [Test]
    public void Constructor_WithoutCph_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new CphVariableStore(null!));
    }

    [Test]
    public void Get_ReadsThePersistedVariableAsString()
    {
        (IInlineInvokeProxy cph, CphProxy proxy) = CphProxy.Create((_, _) => "text");

        string? value = new CphVariableStore(cph).Get("name");

        Assert.That(value, Is.EqualTo("text"));
        Assert.That(proxy.Calls, Has.Count.EqualTo(1));
        Assert.That(proxy.Calls[0].Method, Is.EqualTo("GetGlobalVar"));
        Assert.That(proxy.Calls[0].Arguments, Is.EqualTo(new object[] { "name", true }));
    }

    [TestCase(null)]
    [TestCase("")]
    public void Get_MissingOrEmpty_IsNull(string? stored)
    {
        (IInlineInvokeProxy cph, _) = CphProxy.Create((_, _) => stored);

        Assert.That(new CphVariableStore(cph).Get("name"), Is.Null);
    }

    [Test]
    public void Set_WritesThePersistedVariable()
    {
        (IInlineInvokeProxy cph, CphProxy proxy) = CphProxy.Create((_, _) => null);

        new CphVariableStore(cph).Set("name", "text");

        Assert.That(proxy.Calls[0].Method, Is.EqualTo("SetGlobalVar"));
        Assert.That(proxy.Calls[0].Arguments, Is.EqualTo(new object[] { "name", "text", true }));
    }

    [Test]
    public void Unset_RemovesThePersistedVariable()
    {
        (IInlineInvokeProxy cph, CphProxy proxy) = CphProxy.Create((_, _) => null);

        new CphVariableStore(cph).Unset("name");

        Assert.That(proxy.Calls[0].Method, Is.EqualTo("UnsetGlobalVar"));
        Assert.That(proxy.Calls[0].Arguments, Is.EqualTo(new object[] { "name", true }));
    }

    [Test]
    public void LogWarn_WritesToTheHostLog()
    {
        (IInlineInvokeProxy cph, CphProxy proxy) = CphProxy.Create((_, _) => null);

        new CphVariableStore(cph).LogWarn("message");

        Assert.That(proxy.Calls[0].Method, Is.EqualTo("LogWarn"));
        Assert.That(proxy.Calls[0].Arguments, Is.EqualTo(new object[] { "message" }));
    }

    [Test]
    public void HostException_IsNotCaught()
    {
        (IInlineInvokeProxy cph, _) = CphProxy.Create((_, _) => throw new InvalidOperationException("host"));

        InvalidOperationException? exception = Assert.Throws<InvalidOperationException>(() =>
            new CphVariableStore(cph).Get("name")
        );

        Assert.That(exception!.Message, Is.EqualTo("host"));
    }
}
