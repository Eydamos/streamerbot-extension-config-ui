using System;
using ExtensionConfigUi.Api;

public static class TextExamples
{
    public static ConfigDefinition Plain()
    {
        // region wiki:plain
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "texts")
            .Text("greeting", f => f.Label("Greeting"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptions()
    {
        // region wiki:all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "texts")
            .Text("greeting", f =>
                f.Label("Greeting")
                    .Help("The text that the bot writes in the chat.")
                    .Default("Welcome to the stream!")
                    .Optional()
            )
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition Multiline()
    {
        // region wiki:multiline
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "texts")
            .Text("rules", f =>
                f.Label("Chat rules")
                    .Help("One rule on each line.")
                    .Multiline(4)
                    .Default("Be nice.\nNo spam.\nNo links.")
                    .Optional()
            )
            .Build();
        // endregion

        return definition;
    }
}
