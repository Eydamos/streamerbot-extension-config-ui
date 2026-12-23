using System;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Tests.Storage.Host;
using NUnit.Framework;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Tests.Consumer;

/// <summary>Runs the part of the wiki example that reads the result. <c>ConfigUi.Show</c> itself opens a window.</summary>
[TestFixture]
public class ShowingTheConfigWindowExamplesTests
{
    private static (bool Saved, string Log) Report(ConfigUiResult result)
    {
        (IInlineInvokeProxy cph, CphProxy proxy) = CphProxy.Create((_, _) => null);
        bool saved = new ShowingTheConfigWindow { CPH = cph }.Report(result);
        string log = string.Join(" | ", proxy.Calls.Select(call => call.Method + ": " + call.Arguments[0]));
        return (saved, log);
    }

    private static ConfigUiResult Result(
        ConfigUiStatus status,
        string? message = null,
        ConfigConflict[]? conflicts = null,
        string? installed = null,
        string? required = null
    ) =>
        new(
            status,
            message,
            new[] { new ConfigWarning(ConfigWarningCode.UnreadableValues, "The value was replaced.", "volume") },
            conflicts ?? Array.Empty<ConfigConflict>(),
            installed,
            required
        );

    [Test]
    public void Report_Saved_LogsTheSave()
    {
        Assert.That(
            Report(Result(ConfigUiStatus.Saved)),
            Is.EqualTo((true, "LogInfo: The config was saved. | LogWarn: UnreadableValues: The value was replaced."))
        );
    }

    [Test]
    public void Report_Cancelled_LogsTheClose()
    {
        Assert.That(
            Report(Result(ConfigUiStatus.Cancelled)),
            Is.EqualTo(
                (
                    false,
                    "LogInfo: The user closed the window without saving. | LogWarn: UnreadableValues: The value was replaced."
                )
            )
        );
    }

    [Test]
    public void Report_Conflict_LogsEachOwner()
    {
        ConfigConflict[] conflicts =
        {
            new("subathon", "bob.other", "anna.subathon"),
            new("subathon_schema", null, "anna.subathon"),
        };

        Assert.That(
            Report(Result(ConfigUiStatus.Conflict, "Conflict.", conflicts)).Log,
            Is.EqualTo(
                "LogWarn: subathon belongs to bob.other | LogWarn: subathon_schema belongs to an unknown owner | LogWarn: UnreadableValues: The value was replaced."
            )
        );
    }

    [Test]
    public void Report_LibraryTooOld_LogsBothVersions()
    {
        Assert.That(
            Report(Result(ConfigUiStatus.LibraryTooOld, "Too old.", installed: "0.5.0", required: "1.2.0")).Log,
            Is.EqualTo(
                "LogWarn: Installed: 0.5.0, required: 1.2.0 | LogWarn: UnreadableValues: The value was replaced."
            )
        );
    }

    [Test]
    public void Report_Failed_LogsTheMessage()
    {
        Assert.That(
            Report(Result(ConfigUiStatus.Failed, "Saving failed.")).Log,
            Is.EqualTo("LogError: Saving failed. | LogWarn: UnreadableValues: The value was replaced.")
        );
    }
}
