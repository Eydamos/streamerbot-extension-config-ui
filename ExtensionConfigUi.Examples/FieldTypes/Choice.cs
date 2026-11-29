using System;
using ExtensionConfigUi.Api;

public static class ChoiceExamples
{
    public static ConfigDefinition Basic()
    {
        // region wiki:basic
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "choices")
            .Choice("mode", f =>
                f.Label("Mode")
                    .Option("fast", "Fast")
                    .Option("slow", o => o.Label("Slow").Label("de", "Langsam"))
                    .Default("fast")
            )
            .Build();
        // endregion

        return definition;
    }
}
