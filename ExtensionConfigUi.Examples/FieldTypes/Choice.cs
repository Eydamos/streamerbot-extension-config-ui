using System;
using ExtensionConfigUi.Api;

public static class ChoiceExamples
{
    public static ConfigDefinition Plain()
    {
        // region wiki:plain
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "choices")
            .Choice("mode", f => f.Label("Mode").Option("fast", "Fast").Option("slow", "Slow"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptions()
    {
        // region wiki:all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "choices")
            .Choice("mode", f =>
                f.Label("Mode")
                    .Help("How fast the alerts play.")
                    .Option("fast", "Fast")
                    .Option("slow", o => o.Label("Slow").Label("de", "Langsam"))
                    .Default("fast")
                    .Optional()
            )
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition Opened()
    {
        // region wiki:opened
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "choices")
            .Choice("sound", f =>
                f.Label("Alert sound")
                    .Help("The sound that plays for a new follower.")
                    .Option("bell", "Bell")
                    .Option("chime", "Chime")
                    .Option("drum", "Drum roll")
                    .Option("fanfare", "Fanfare")
                    .Option("horn", "Horn")
                    .Option("pop", "Pop")
                    .Option("whistle", "Whistle")
                    .Default("chime")
            )
            .Build();
        // endregion

        return definition;
    }
}
