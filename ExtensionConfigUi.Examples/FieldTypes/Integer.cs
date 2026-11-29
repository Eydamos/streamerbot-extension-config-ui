using System;
using ExtensionConfigUi.Api;

public static class IntegerExamples
{
    public static ConfigDefinition Basic()
    {
        // region wiki:basic
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "numbers")
            .Integer("count", f => f.Label("Count").Min(1).Max(100).Step(1).Default(10))
            .Integer("limit", f => f.Label("Limit").Min(0).Max(1000).NoSlider().Optional())
            .Build();
        // endregion

        return definition;
    }
}
