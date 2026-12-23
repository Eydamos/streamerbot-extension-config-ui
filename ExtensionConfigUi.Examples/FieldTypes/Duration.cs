using System;
using ExtensionConfigUi.Api;

public static class DurationExamples
{
    public static ConfigDefinition Plain()
    {
        // region wiki:plain
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "durations")
            .Duration("cooldown", f => f.Label("Cooldown"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition WithDays()
    {
        // region wiki:with-days
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "durations")
            .Duration("retention", f => f.Label("Keep for").AllowDays())
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptions()
    {
        // region wiki:all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "durations")
            .Duration("retention", f =>
                f.Label("Keep for")
                    .Help("How long the bot keeps the points of a viewer.")
                    .Min(TimeSpan.FromHours(1))
                    .Max(TimeSpan.FromDays(30))
                    .Default(new TimeSpan(7, 12, 0, 0))
                    .AllowDays()
                    .Optional()
            )
            .Build();
        // endregion

        return definition;
    }
}
