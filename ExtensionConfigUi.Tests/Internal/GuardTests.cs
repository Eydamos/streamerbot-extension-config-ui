using System;
using ExtensionConfigUi.Internal;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Internal;

[TestFixture]
public class GuardTests
{
    [Test]
    public void NotNull_WithValue_ReturnsTheSameInstance()
    {
        object value = new object();

        object result = Guard.NotNull(value, nameof(value));

        Assert.That(result, Is.SameAs(value));
    }

    [Test]
    public void NotNull_WithNull_ThrowsWithTheParameterName()
    {
        string? value = null;

        ArgumentNullException? exception = Assert.Throws<ArgumentNullException>(() =>
            Guard.NotNull(value, nameof(value))
        );

        Assert.That(exception!.ParamName, Is.EqualTo("value"));
    }
}
