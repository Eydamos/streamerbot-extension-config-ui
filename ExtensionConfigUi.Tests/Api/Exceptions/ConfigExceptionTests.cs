using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api.Exceptions;

[TestFixture]
public class ConfigExceptionTests
{
    [Test]
    public void ConfigException_IsAbstract_SoOnlyTheSpecificExceptionsAreThrown()
    {
        Assert.That(typeof(ConfigException).IsAbstract, Is.True);
    }

    [Test]
    public void Constructor_WithMessage_KeepsTheMessage()
    {
        ConfigException exception = new TestException("Something failed.");

        Assert.That(exception.Message, Is.EqualTo("Something failed."));
    }

    [Test]
    public void Constructor_WithInnerException_KeepsBoth()
    {
        var inner = new InvalidOperationException("Inner.");

        ConfigException exception = new TestException("Outer.", inner);

        Assert.That(exception.Message, Is.EqualTo("Outer."));
        Assert.That(exception.InnerException, Is.SameAs(inner));
    }

    private sealed class TestException : ConfigException
    {
        public TestException(string message)
            : base(message) { }

        public TestException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
