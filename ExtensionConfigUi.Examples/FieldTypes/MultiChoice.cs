using System;
using ExtensionConfigUi.Api;

public static class MultiChoiceExamples
{
    public static ConfigDefinition Plain()
    {
        // region wiki:plain
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "multiple_choices")
            .MultiChoice("platforms", f => f.Label("Platforms").Option("twitch", "Twitch").Option("youtube", "YouTube"))
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition AllOptions()
    {
        // region wiki:all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "multiple_choices")
            .MultiChoice("platforms", f =>
                f.Label("Platforms")
                    .Help("Where the bot posts the message.")
                    .Option("twitch", "Twitch")
                    .Option("youtube", o => o.Label("YouTube").Label("de", "YouTube"))
                    .Option("kick", "Kick")
                    .Option("trovo", "Trovo")
                    .Default("twitch", "youtube")
                    .MinSelected(1)
                    .MaxSelected(3)
                    .Optional()
            )
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition List()
    {
        // region wiki:list
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "multiple_choices")
            .MultiChoice("platforms", f =>
                f.Label("Platforms").Option("twitch", "Twitch").Option("youtube", "YouTube").AsList()
            )
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition ListAllOptions()
    {
        // region wiki:list-all-options
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "multiple_choices")
            .MultiChoice("days", f =>
                f.Label("Stream days")
                    .Help("The days with a stream. Use the search to find a day.")
                    .Option("mon", "Monday")
                    .Option("tue", "Tuesday")
                    .Option("wed", "Wednesday")
                    .Option("thu", "Thursday")
                    .Option("fri", "Friday")
                    .Option("sat", "Saturday")
                    .Option("sun", "Sunday")
                    .Option("holiday", "Holidays")
                    .Default("fri", "sat")
                    .MinSelected(1)
                    .MaxSelected(5)
                    .Optional()
                    .AsList()
            )
            .Build();
        // endregion

        return definition;
    }

    public static ConfigDefinition Opened()
    {
        // region wiki:opened
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "multiple_choices")
            .MultiChoice("games", f =>
                f.Label("Games")
                    .Help("The games that the overlay shows.")
                    .Option("chess", "Chess")
                    .Option("darts", "Darts")
                    .Option("golf", "Golf")
                    .Option("poker", "Poker")
                    .Option("quiz", "Quiz")
                    .Option("racing", "Racing")
                    .Option("soccer", "Soccer")
                    .Option("tennis", "Tennis")
                    .Option("trivia", "Trivia")
                    .Default("chess", "quiz")
            )
            .Build();
        // endregion

        return definition;
    }
}
