using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using Streamer.bot.Plugin.Interface;

// The class looks like the class of an inline action: CPH is the object that Streamer.bot gives to the action.
// The config is the one of DescribingAConfig.Quickstart.
public class ReadingAConfig
{
    public IInlineInvokeProxy CPH { get; set; }

    public string Quickstart()
    {
        // region wiki:reading-quickstart
        var reader = new ConfigReader(CPH, "subathon", "anna");
        string greeting = reader.Get<string>("greeting");
        decimal volume = reader.Get<decimal>("volume");
        // endregion

        return greeting + " " + volume;
    }

    public string Forms()
    {
        var reader = new ConfigReader(CPH, "subathon", "anna");

        // region wiki:reading-forms
        // The field has a default, so it is never empty.
        string greeting = reader.Get<string>("greeting");

        // "mode" is optional without a default and can be empty.
        string mode = reader.Get("mode", "fast");
        string modeOrNull = reader.GetStringOrNull("mode");
        bool hasMode = reader.TryGet("mode", out string chosen);

        // A number field can be read as another number type, if the value fits.
        double? volume = reader.GetOrNull<double>("volume");
        // endregion

        return greeting + mode + modeOrNull + hasMode + chosen + volume;
    }

    public string HandlingErrors()
    {
        // region wiki:reading-errors
        try
        {
            var reader = new ConfigReader(CPH, "subathon", "anna");
            return reader.Get<string>("greeting");
        }
        catch (ConfigNotFoundException)
        {
            CPH.LogError("The config is not set up. Run the setup action first.");
        }
        catch (ConfigException exception)
        {
            // The other errors are mistakes in the code: an unknown key, a wrong type, an empty field without fallback.
            CPH.LogError(exception.Message);
        }
        // endregion

        return string.Empty;
    }

    public string Warnings()
    {
        var reader = new ConfigReader(CPH, "subathon", "anna");
        string text = string.Empty;

        // region wiki:reading-warnings
        foreach (ConfigWarning warning in reader.Warnings)
        {
            text += warning.Code + ": " + warning.Message + Environment.NewLine;
        }
        // endregion

        return text;
    }
}
