using System;
using ExtensionConfigUi.Api;

public static class PagesAndGroups
{
    public static ConfigDefinition Groups()
    {
        // region wiki:groups
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "alerts")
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
                p.Title("General").Icon("Settings").Text("channel", f => f.Label("Channel").Default("anna"))
            )
            .Page("platforms", p =>
                p.Title("Platforms")
                    .Icon("Globe")
                    .Page("twitch", t =>
                        t.Title("Twitch")
                            .Subtitle("Chat and rewards")
                            .Group("emotes", g =>
                                g.Title("Emote handlers")
                                    .Expanded()
                                    .Switch("emotes_enabled", defaultOn: true)
                                    .Bool("bttv", f => f.Label("BetterTTV"))
                                    .Duration("cooldown", f => f.Label("Cooldown").AllowDays().Optional())
                            )
                    )
            )
            .Build();
        // endregion

        return definition;
    }
}
