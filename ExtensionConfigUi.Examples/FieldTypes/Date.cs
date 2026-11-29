using System;
using ExtensionConfigUi.Api;

public static class DateExamples
{
    public static ConfigDefinition Basic()
    {
        // region wiki:basic
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "calendar")
            .Date("event_day", f =>
                f.Label("Event day").Min(new DateTime(2026, 1, 1)).Default(new DateTime(2026, 12, 24))
            )
            .Build();
        // endregion

        return definition;
    }
}
