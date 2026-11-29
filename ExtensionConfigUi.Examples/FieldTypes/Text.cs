using System;
using ExtensionConfigUi.Api;

public static class TextExamples
{
    public static ConfigDefinition Basic()
    {
        // region wiki:basic
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "texts")
            .Text("name", f => f.Label("Name").Default("Anna"))
            .Text("notes", f => f.Label("Notes").Multiline(4).Optional())
            .Build();
        // endregion

        return definition;
    }
}
