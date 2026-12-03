using System;
using ExtensionConfigUi.Api;

public static class BoolExamples
{
    public static ConfigDefinition Plain()
    {
        // region wiki:plain
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "switches")
            .Bool("enabled", f => f.Label("Enabled"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptions()
    {
        // region wiki:all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "switches")
            .Bool("enabled", f => f.Label("Enabled").Help("Turns the alerts on or off.").Default(true))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition Checkbox()
    {
        // region wiki:checkbox
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "switches")
            .Bool("verbose", f => f.Label("Verbose log").AsCheckbox())
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition CheckboxAllOptions()
    {
        // region wiki:checkbox-all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "switches")
            .Bool("verbose", f =>
                f.Label("Verbose log").Help("Writes every step to the log of Streamer.bot.").Default(true).AsCheckbox()
            )
            .Build();
        // endregion

        return definition;
    }
}
