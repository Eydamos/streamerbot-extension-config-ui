using System;
using ExtensionConfigUi.Api;

public static class BoolExamples
{
    public static ConfigDefinition Basic()
    {
        // region wiki:basic
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "switches")
            .Bool("enabled", f => f.Label("Enabled").Default(true))
            .Bool("verbose", f => f.Label("Verbose log").AsCheckbox())
            .Build();
        // endregion

        return definition;
    }
}
