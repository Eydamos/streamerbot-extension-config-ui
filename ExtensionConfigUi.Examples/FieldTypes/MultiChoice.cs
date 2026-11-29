using System;
using ExtensionConfigUi.Api;

public static class MultiChoiceExamples
{
    public static ConfigDefinition Basic()
    {
        // region wiki:basic
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "tags")
            .MultiChoice("tags", f =>
                f.Label("Tags")
                    .Option("news", "News")
                    .Option("music", "Music")
                    .Option("games", "Games")
                    .Default("news")
                    .MinSelected(1)
                    .MaxSelected(2)
                    .AsList()
            )
            .Build();
        // endregion

        return definition;
    }
}
