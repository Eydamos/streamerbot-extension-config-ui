using System;
using ExtensionConfigUi.Api;

public static class DecimalExamples
{
    public static ConfigDefinition Plain()
    {
        // region wiki:plain
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Decimal("factor", f => f.Label("Factor"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MinOnly()
    {
        // region wiki:min-only
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Decimal("price", f => f.Label("Price").Min(0))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MaxOnly()
    {
        // region wiki:max-only
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Decimal("delay_seconds", f => f.Label("Delay (seconds)").Max(2.5m))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition StepOnly()
    {
        // region wiki:step-only
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Decimal("speed", f => f.Label("Speed").Step(0.25m))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MinAndStep()
    {
        // region wiki:min-and-step
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Decimal("scale", f => f.Label("Scale").Min(0.5m).Step(0.5m))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MinAndMax()
    {
        // region wiki:min-and-max
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Decimal("volume", f => f.Label("Volume").Min(0).Max(1))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MinMaxAndStep()
    {
        // region wiki:min-max-and-step
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Decimal("volume", f => f.Label("Volume").Min(0).Max(1).Step(0.1m))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition MinMaxNoSlider()
    {
        // region wiki:min-max-no-slider
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Decimal("opacity", f => f.Label("Opacity").Min(0).Max(1).NoSlider())
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptions()
    {
        // region wiki:all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Decimal("volume", f =>
                f.Label("Volume")
                    .Help("How loud the alerts play, from 0 to 1.")
                    .Min(0)
                    .Max(1)
                    .Step(0.05m)
                    .Default(0.75m)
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
            .Decimal("speed", f =>
                f.Label("Speed")
                    .Help("How fast the text scrolls.")
                    .Min(0.5m)
                    .Max(3)
                    .Step(0.25m)
                    .Default(1.5m)
                    .Optional()
                    .NoSlider()
            )
            .Build();
        // endregion

        return definition;
    }
}
