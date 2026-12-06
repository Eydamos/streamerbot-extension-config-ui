using System;
using ExtensionConfigUi.Api;

public static class IntegerExamples
{
    public static ConfigDefinition Plain()
    {
        // region wiki:plain
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("count", f => f.Label("Count"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MinOnly()
    {
        // region wiki:min-only
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("count", f => f.Label("Count").Min(1))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MaxOnly()
    {
        // region wiki:max-only
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("retries", f => f.Label("Retries").Max(10))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition StepOnly()
    {
        // region wiki:step-only
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("batch_size", f => f.Label("Batch size").Step(5))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MinAndStep()
    {
        // region wiki:min-and-step
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("delay_ms", f => f.Label("Delay (ms)").Min(100).Step(50))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MinAndMax()
    {
        // region wiki:min-and-max
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("volume", f => f.Label("Volume").Min(0).Max(100))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MinMaxAndStep()
    {
        // region wiki:min-max-and-step
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("volume", f => f.Label("Volume").Min(0).Max(100).Step(5))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MinMaxNoSlider()
    {
        // region wiki:min-max-no-slider
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("port", f => f.Label("Port").Min(1).Max(65535).NoSlider())
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptions()
    {
        // region wiki:all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("volume", f =>
                f.Label("Volume")
                    .Help("How loud the alerts play, in percent.")
                    .Min(0)
                    .Max(100)
                    .Step(5)
                    .Default(50)
                    .Optional()
            )
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptionsNoSlider()
    {
        // region wiki:all-options-no-slider
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("port", f =>
                f.Label("Port")
                    .Help("The port of the overlay server.")
                    .Min(1024)
                    .Max(65535)
                    .Step(1)
                    .Default(8080)
                    .Optional()
                    .NoSlider()
            )
            .Build();
        // endregion

        return definition;
    }
}
