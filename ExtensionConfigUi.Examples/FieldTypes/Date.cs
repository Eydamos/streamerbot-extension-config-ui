using System;
using ExtensionConfigUi.Api;

public static class DateExamples
{
    public static ConfigDefinition Plain()
    {
        // region wiki:plain
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "dates")
            .Date("event_day", f => f.Label("Event day"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptions()
    {
        // region wiki:all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "dates")
            .Date("event_day", f =>
                f.Label("Event day")
                    .Help("The day of the charity stream.")
                    .Min(new DateTime(2026, 12, 1))
                    .Max(new DateTime(2026, 12, 31))
                    .Default(new DateTime(2026, 12, 24))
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
            .Date("event_day", f =>
                f.Label("Event day")
                    .Help("Only days from December 5 to December 20 can be chosen.")
                    .Min(new DateTime(2026, 12, 5))
                    .Max(new DateTime(2026, 12, 20))
                    .Default(new DateTime(2026, 12, 12))
            )
            .Build();
        // endregion

        return definition;
    }
}
