using System;
using ExtensionConfigUi.Api;

public static class DescribingAConfig
{
    public static ConfigDefinition Quickstart()
    {
        // region wiki:quickstart
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "subathon")
            .Version("1.2.0")
            .Text("greeting", f => f.Label("Greeting").Default("Hello"))
            .Decimal("volume", f => f.Label("Volume").Min(0).Max(1).Step(0.1m).Default(0.5m))
            .Choice("mode", f => f.Label("Mode").Optional().Option("fast", "Fast").Option("slow", "Slow"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition TitleAndHelp()
    {
        // region wiki:title-and-help
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "overlay")
            .Title("Overlay settings")
            .Bool("visible", f =>
                f.Label("Show the overlay").Help("Turn this off to hide the overlay without removing it.").Default(true)
            )
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition RequiredAndOptional()
    {
        // region wiki:required-and-optional
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "goals")
            .Text("title", f => f.Label("Goal title").Default("Sub goal"))
            .Integer("target", f => f.Label("Target").Min(1))
            .Integer("limit", f => f.Label("Limit").Optional())
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition VersionAndLibrary()
    {
        // region wiki:version-and-library
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "subathon")
            .Version("2.0.0-beta.1")
            .RequireLibrary("1.0.0")
            .Bool("enabled", f => f.Label("Enabled").Default(true))
            .Build();
        // endregion

        return definition;
    }
}
