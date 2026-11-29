using System;
using ExtensionConfigUi.Api;

public static class DecimalExamples
{
    public static ConfigDefinition Basic()
    {
        // region wiki:basic
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "volumes")
            .Decimal("volume", f => f.Label("Volume").Min(0).Max(1).Step(0.1m).Default(0.5m))
            .Decimal("factor", f => f.Label("Factor").NoSlider().Optional())
            .Build();
        // endregion

        return definition;
    }
}
