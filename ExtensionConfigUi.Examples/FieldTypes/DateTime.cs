using System;
using ExtensionConfigUi.Api;

public static class DateTimeExamples
{
    public static ConfigDefinition Basic()
    {
        // region wiki:basic
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "launch")
            .DateTime("starts_at", f => f.Label("Starts at").Default(new DateTime(2026, 12, 24, 18, 30, 0)).Optional())
            .Build();
        // endregion

        return definition;
    }
}
