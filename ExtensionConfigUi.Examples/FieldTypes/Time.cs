using System;
using ExtensionConfigUi.Api;

public static class TimeExamples
{
    public static ConfigDefinition Plain()
    {
        // region wiki:plain
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "times")
            .Time("start", f => f.Label("Start"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptions()
    {
        // region wiki:all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "times")
            .Time("start", f =>
                f.Label("Start")
                    .Help("When the stream starts.")
                    .Min(TimeSpan.FromHours(8))
                    .Max(TimeSpan.FromHours(22))
                    .Default(new TimeSpan(18, 30, 0))
                    .Optional()
            )
            .Build();
        // endregion

        return definition;
    }
}
