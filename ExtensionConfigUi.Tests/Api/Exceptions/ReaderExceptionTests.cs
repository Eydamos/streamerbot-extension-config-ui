using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api.Exceptions;

[TestFixture]
public class ReaderExceptionTests
{
    [Test]
    public void EveryReaderException_IsASealedConfigException()
    {
        Type[] types =
        {
            typeof(ConfigNotFoundException),
            typeof(ConfigKeyException),
            typeof(ConfigTypeException),
            typeof(ConfigEmptyValueException),
            typeof(ConfigUnreadableException),
        };

        foreach (Type type in types)
        {
            Assert.That(type.IsSealed, Is.True, type.Name);
            Assert.That(typeof(ConfigException).IsAssignableFrom(type), Is.True, type.Name);
        }
    }

    [Test]
    public void Constructors_KeepTheMessage()
    {
        Assert.That(new ConfigNotFoundException("a").Message, Is.EqualTo("a"));
        Assert.That(new ConfigKeyException("b").Message, Is.EqualTo("b"));
        Assert.That(new ConfigTypeException("c").Message, Is.EqualTo("c"));
        Assert.That(new ConfigEmptyValueException("d").Message, Is.EqualTo("d"));
        Assert.That(new ConfigUnreadableException("e").Message, Is.EqualTo("e"));
    }
}
