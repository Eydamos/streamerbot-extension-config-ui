using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Writing;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Tests.Storage.Host;
using NUnit.Framework;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Tests.Consumer;

/// <summary>Runs the reader examples of the wiki against the config of <c>DescribingAConfig.Quickstart</c>.</summary>
[TestFixture]
[SetCulture("en-US")]
public class ReadingAConfigExamplesTests
{
    private static (ReadingAConfig Example, FakeVariableStore Store, CphProxy Proxy) Setup(bool saved)
    {
        var store = new FakeVariableStore();
        if (saved)
        {
            ConfigDescription description = DescribingAConfig.Quickstart().Description;
            WriteResult result = new ConfigStorage(store).Write(
                description,
                ConfigValues.Defaults(description),
                ConflictResolution.None
            );
            Assert.That(result.Status, Is.EqualTo(WriteStatus.Written));
        }

        (IInlineInvokeProxy cph, CphProxy proxy) = CphProxy.Create(
            (method, arguments) =>
            {
                if (method == "GetGlobalVar")
                {
                    return store.Get((string)arguments[0]!);
                }

                if (method == "LogWarn")
                {
                    store.LogWarn((string)arguments[0]!);
                }

                return null;
            }
        );
        return (new ReadingAConfig { CPH = cph }, store, proxy);
    }

    [Test]
    public void Quickstart_ReadsTheSavedDefaults()
    {
        Assert.That(Setup(saved: true).Example.Quickstart(), Is.EqualTo("Hello 0.5"));
    }

    [Test]
    public void Forms_ReadAnEmptyOptionalFieldInEveryForm()
    {
        Assert.That(Setup(saved: true).Example.Forms(), Is.EqualTo("HellofastFalse0.5"));
    }

    [Test]
    public void HandlingErrors_ReturnsTheValueOrLogsTheError()
    {
        Assert.That(Setup(saved: true).Example.HandlingErrors(), Is.EqualTo("Hello"));

        (ReadingAConfig example, _, CphProxy proxy) = Setup(saved: false);

        Assert.That(example.HandlingErrors(), Is.Empty);
        Assert.That(
            proxy.Calls,
            Has.Some.Matches<(string Method, object?[] Arguments)>(call => call.Method == "LogError")
        );
    }

    [Test]
    public void Warnings_ListsTheWarningsOfTheReader()
    {
        (ReadingAConfig example, FakeVariableStore store, _) = Setup(saved: true);
        store.With("subathon", store.Peek("subathon")!.Replace("\"volume\":0.5", "\"volume\":\"loud\""));

        Assert.That(example.Warnings(), Does.StartWith("InvalidValue:"));
    }
}
