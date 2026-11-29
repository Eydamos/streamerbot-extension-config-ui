using System;
using ExtensionConfigUi.Api;

public static class Localization
{
    public static ConfigDefinition Texts()
    {
        // region wiki:texts
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "greetings")
            .Title("Greetings")
            .Title("de", "Begrüßungen")
            .Text("greeting", f =>
                f.Label("Greeting")
                    .Label("de", "Begrüßung")
                    .Label("de-CH", "Grüessli")
                    .Help("Said to every new viewer.")
                    .Help("de", "Wird jedem neuen Zuschauer gesagt.")
                    .Default("Hello")
            )
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition Options()
    {
        // region wiki:options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "modes")
            .Choice("mode", f =>
                f.Label("Mode")
                    .Label("de", "Modus")
                    .Option("fast", o => o.Label("Fast").Label("de", "Schnell"))
                    .Option("slow", o => o.Label("Slow").Label("de", "Langsam"))
            )
            .Build();
        // endregion

        return definition;
    }
}
