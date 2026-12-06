using System;
using ExtensionConfigUi.Api;

public static class DateTimeExamples
{
    public static ConfigDefinition Plain()
    {
        // region wiki:plain
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "dates")
            .DateTime("starts_at", f => f.Label("Starts at"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptions()
    {
        // region wiki:all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "dates")
            .DateTime("starts_at", f =>
                f.Label("Starts at")
                    .Help("When the giveaway starts.")
                    .Min(new DateTime(2026, 12, 1, 0, 0, 0))
                    .Max(new DateTime(2026, 12, 31, 23, 59, 0))
                    .Default(new DateTime(2026, 12, 24, 18, 30, 0))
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
            .Create("anna", "dates")
            .DateTime("starts_at", f =>
                f.Label("Starts at")
                    .Help("Only days from December 5 to December 20 can be chosen.")
                    .Min(new DateTime(2026, 12, 5, 0, 0, 0))
                    .Max(new DateTime(2026, 12, 20, 23, 59, 0))
                    .Default(new DateTime(2026, 12, 12, 18, 30, 0))
            )
            .Build();
        // endregion

        return definition;
    }
}
