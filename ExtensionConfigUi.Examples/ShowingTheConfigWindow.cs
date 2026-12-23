using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using Streamer.bot.Plugin.Interface;

// The class looks like the class of an inline action: CPH is the object that Streamer.bot gives to the action.
// Show opens a window, so the tests only compile those methods. Report runs in the tests.
public class ShowingTheConfigWindow
{
    public IInlineInvokeProxy CPH { get; set; }

    public bool Quickstart()
    {
        // region wiki:show-quickstart
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "subathon")
            .Title("Subathon")
            .Text("greeting", f => f.Label("Greeting").Default("Welcome!"))
            .Integer("volume", f => f.Label("Volume").Min(0).Max(100).Default(80))
            .Build();

        ConfigUiResult result = ConfigUi.Show(definition, CPH);
        return result.IsSaved;
        // endregion
    }

    public bool Result()
    {
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "subathon")
            .RequireLibrary("0.5.0")
            .Text("greeting", f => f.Label("Greeting"))
            .Build();

        return Report(ConfigUi.Show(definition, CPH));
    }

    // Runs in the tests with a result for each status.
    public bool Report(ConfigUiResult result)
    {
        // region wiki:show-result
        switch (result.Status)
        {
            case ConfigUiStatus.Saved:
                CPH.LogInfo("The config was saved.");
                break;
            case ConfigUiStatus.Cancelled:
                CPH.LogInfo("The user closed the window without saving.");
                break;
            case ConfigUiStatus.Conflict:
                foreach (ConfigConflict conflict in result.Conflicts)
                {
                    CPH.LogWarn(conflict.Variable + " belongs to " + (conflict.StoredAuthor ?? "an unknown owner"));
                }

                break;
            case ConfigUiStatus.LibraryTooOld:
                CPH.LogWarn("Installed: " + result.InstalledVersion + ", required: " + result.RequiredVersion);
                break;
            case ConfigUiStatus.Failed:
                CPH.LogError(result.Message);
                break;
        }

        foreach (ConfigWarning warning in result.Warnings)
        {
            CPH.LogWarn(warning.Code + ": " + warning.Message);
        }
        // endregion

        return result.IsSaved;
    }
}
