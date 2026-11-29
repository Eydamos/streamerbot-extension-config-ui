using System;
using ExtensionConfigUi.Api;

public static class TimeExamples
{
    public static ConfigDefinition Basic()
    {
        // region wiki:basic
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "schedule")
            .Time("start", f =>
                f.Label("Start").Min(TimeSpan.FromHours(8)).Max(TimeSpan.FromHours(22)).Default(TimeSpan.FromHours(18))
            )
            .Build();
        // endregion

        return definition;
    }
}
