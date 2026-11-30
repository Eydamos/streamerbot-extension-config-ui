using System;
using ExtensionConfigUi.Storage.Host;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Storage.Host;

[TestFixture]
public class HostCallTests
{
    [Test]
    public void TryRun_ActionSucceeds_ReturnsTrueWithoutError()
    {
        bool ran = false;

        bool succeeded = HostCall.TryRun(() => ran = true, out string error);

        Assert.That(succeeded, Is.True);
        Assert.That(ran, Is.True);
        Assert.That(error, Is.Empty);
    }

    [Test]
    public void TryRun_ActionThrows_ReturnsFalseWithTheMessage()
    {
        bool succeeded = HostCall.TryRun(() => throw new InvalidOperationException("host"), out string error);

        Assert.That(succeeded, Is.False);
        Assert.That(error, Is.EqualTo("host"));
    }

    [Test]
    public void TryRun_FunctionSucceeds_ReturnsTheResult()
    {
        bool succeeded = HostCall.TryRun(() => "value", out string? result, out string error);

        Assert.That(succeeded, Is.True);
        Assert.That(result, Is.EqualTo("value"));
        Assert.That(error, Is.Empty);
    }

    [Test]
    public void TryRun_FunctionThrows_ReturnsFalseWithoutResult()
    {
        bool succeeded = HostCall.TryRun<string>(
            () => throw new InvalidOperationException("host"),
            out string? result,
            out string error
        );

        Assert.That(succeeded, Is.False);
        Assert.That(result, Is.Null);
        Assert.That(error, Is.EqualTo("host"));
    }
}
