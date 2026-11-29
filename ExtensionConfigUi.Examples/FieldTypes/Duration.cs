using System;
using ExtensionConfigUi.Api;

public static class DurationExamples
{
    public static ConfigDefinition Basic()
    {
        // region wiki:basic
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "timers")
            .Duration("cooldown", f =>
                f.Label("Cooldown")
                    .Min(TimeSpan.FromSeconds(10))
                    .Max(TimeSpan.FromHours(1))
                    .Default(TimeSpan.FromMinutes(5))
            )
            .Duration("break_length", f => f.Label("Break length").AllowDays().Optional())
            .Build();
        // endregion

        return definition;
    }
}
