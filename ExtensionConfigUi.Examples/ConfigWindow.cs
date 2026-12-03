using System;
using ExtensionConfigUi.Api;

public static class ConfigWindowExamples
{
    public static ConfigDefinition Overview()
    {
        // region wiki:overview
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "alerts")
            .Title("Alerts")
            .Version("1.0.0")
            .Text("channel", f => f.Label("Channel").Help("The channel that the alerts watch.").Default("anna"))
            .Integer("volume", f => f.Label("Volume").Min(0).Max(100).Step(5).Default(80))
            .Choice("sound", f =>
                f.Label("Sound").Option("bell", "Bell").Option("chime", "Chime").Default("bell").Optional()
            )
            .Bool("enabled", f => f.Label("Enabled").Help("Turns all alerts on or off.").Default(true))
            .Build();
        // endregion

        return definition;
    }

    // The same config in the light theme.
    public static ConfigDefinition OverviewLight() => Overview();

    public static ConfigDefinition WithErrors()
    {
        // region wiki:with-errors
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "giveaway")
            .Title("Giveaway")
            .Text("keyword", f => f.Label("Keyword").Help("The word that viewers type to join."))
            .Integer("winners", f => f.Label("Winners").Min(1).NoSlider())
            .MultiChoice("platforms", f =>
                f.Label("Platforms").Option("twitch", "Twitch").Option("youtube", "YouTube").AsList()
            )
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition Pages()
    {
        // region wiki:pages
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "streaming")
            .Title("Streaming")
            .Page("general", p =>
                p.Title("General")
                    .Icon("Settings")
                    .Text("channel", f => f.Label("Channel").Default("anna"))
                    .Group("sounds", g =>
                        g.Title("Sounds")
                            .Help("Which sounds the alerts play.")
                            .Expanded()
                            .Bool("follow", f => f.Label("Play on follow").Default(true))
                            .Bool("raid", f => f.Label("Play on raid"))
                    )
                    .Group("emotes", g =>
                        g.Title("Emote handlers")
                            .Switch("emotes_enabled", defaultOn: true)
                            .Bool("bttv", f => f.Label("BetterTTV"))
                            .Bool("seventv", f => f.Label("SevenTV"))
                    )
            )
            .Page("platforms", p =>
                p.Title("Platforms")
                    .Icon("Globe")
                    .Page("twitch", t =>
                        t.Title("Twitch")
                            .Subtitle("Chat and rewards")
                            .Bool("rewards", f => f.Label("Use channel rewards"))
                    )
                    .Page("youtube", y =>
                        y.Title("YouTube")
                            .Subtitle("Live chat")
                            .Integer("poll", f => f.Label("Poll every (seconds)").Min(1).Max(60).Default(5))
                    )
            )
            .Build();
        // endregion

        return definition;
    }

    // The same config with the page "Platforms" chosen, which has pages below it.
    public static ConfigDefinition PagesFolder() => Pages();
}
