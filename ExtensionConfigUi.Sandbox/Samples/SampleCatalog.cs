using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Storage.Host;

namespace ExtensionConfigUi.Sandbox.Samples;

/// <summary>The configs of the sandbox. They show every field and the structure, and one big form.</summary>
internal static class SampleCatalog
{
    public static IReadOnlyList<Sample> All { get; } =
        new List<Sample>
        {
            new("Simple", Simple),
            new("All field types", AllFieldTypes),
            new("All field types (optional, with help)", AllOptionalWithHelp),
            new("Pages and groups", PagesAndGroups),
            new("Many fields (200)", ManyFields),
            new("Conflict: values of another extension", () => Shared("conflict_foreign"), StoreForeignValues),
            new("Conflict: values that cannot be read", () => Shared("conflict_unreadable"), StoreUnreadableValues),
            new("Conflict: JSON without an author", () => Shared("conflict_no_author"), StoreValuesWithoutAuthor),
        };

    // The conflict samples share their fields, so the values of the other extension fit the form.
    private static ConfigDefinition Shared(string name) =>
        ConfigBuilder
            .Create("sandbox", name)
            .Title("Shared config")
            .Text("name", f => f.Label("Name").Default("Anna"))
            .Integer("count", f => f.Label("Count").Min(1).Max(100).Default(10))
            .Bool("enabled", f => f.Label("Enabled").Default(true))
            .Build();

    private static void StoreForeignValues(IVariableStore store) =>
        store.Set(
            "conflict_foreign",
            "{\"$format\":\"1.0.0\",\"$version\":\"1.0.0\",\"$author\":\"bob.other_extension\","
                + "\"name\":\"Bob\",\"count\":42,\"enabled\":false}"
        );

    private static void StoreUnreadableValues(IVariableStore store) =>
        store.Set("conflict_unreadable", "just some text");

    private static void StoreValuesWithoutAuthor(IVariableStore store) =>
        store.Set("conflict_no_author", "{\"volume\":3}");

    private static ConfigDefinition Simple() =>
        ConfigBuilder
            .Create("sandbox", "simple")
            .Title("Simple config")
            .Text("name", f => f.Label("Name").Help("How the extension calls you.").Default("Anna"))
            .Integer("count", f => f.Label("Count").Min(1).Max(100).Default(10))
            .Bool("enabled", f => f.Label("Enabled").Default(true))
            .Build();

    private static ConfigDefinition AllFieldTypes() =>
        ConfigBuilder
            .Create("sandbox", "all_field_types")
            .Version("1.0.0")
            .Text("name", f => f.Label("Text").Help("A text of one line.").Default("Anna"))
            .Text("notes", f => f.Label("Multiline text").Multiline(4).Optional())
            .Integer("count", f => f.Label("Whole number with slider").Min(0).Max(100).Step(1).Default(10))
            .Integer("port", f => f.Label("Whole number without slider").Min(1).Max(65535).NoSlider().Default(8080))
            .Decimal("volume", f => f.Label("Decimal number").Min(0).Max(1).Step(0.1m).Default(0.5m))
            .Decimal("factor", f => f.Label("Optional decimal").NoSlider().Optional())
            .Bool("enabled", f => f.Label("Toggle").Help("A switch.").Default(true))
            .Bool("verbose", f => f.Label("Check box").AsCheckbox())
            .Choice("mode", f =>
                f.Label("Choice").Option("fast", "Fast").Option("slow", "Slow").Option("off", "Off").Default("fast")
            )
            .MultiChoice("tags", f =>
                f.Label("Multiple choice")
                    .Option("news", "News")
                    .Option("music", "Music")
                    .Option("games", "Games")
                    .MinSelected(1)
                    .MaxSelected(2)
                    .Default("news")
            )
            .MultiChoice("days", f =>
                f.Label("Multiple choice as a list")
                    .AsList()
                    .Option("mon", "Monday")
                    .Option("tue", "Tuesday")
                    .Option("wed", "Wednesday")
                    .Optional()
            )
            .Time("start", f =>
                f.Label("Time").Min(TimeSpan.FromHours(8)).Max(TimeSpan.FromHours(22)).Default(TimeSpan.FromHours(18))
            )
            .Date("event_day", f => f.Label("Date").Min(new DateTime(2026, 1, 1)).Default(new DateTime(2026, 12, 24)))
            .DateTime("starts_at", f =>
                f.Label("Date and time").Default(new DateTime(2026, 12, 24, 18, 30, 0)).Optional()
            )
            .Duration("cooldown", f =>
                f.Label("Duration")
                    .Min(TimeSpan.FromSeconds(10))
                    .Max(TimeSpan.FromHours(1))
                    .Default(TimeSpan.FromMinutes(5))
            )
            .Duration("break_length", f => f.Label("Duration with days").AllowDays().Optional())
            .Build();

    // Every field is optional and has a help text, so every button for emptying a field and every help text is on the screen.
    private static ConfigDefinition AllOptionalWithHelp()
    {
        string longText = string.Join("\n", Enumerable.Range(1, 30).Select(line => "Line " + line));
        return ConfigBuilder
            .Create("sandbox", "all_optional")
            .Text("name", f => f.Label("Text").Help("A text of one line.").Optional().Default("Anna"))
            .Text("notes", f =>
                f.Label("Multiline text")
                    .Help("Several lines. The button stays in the corner.")
                    .Multiline(4)
                    .Optional()
                    .Default(longText)
            )
            .Integer("count", f =>
                f.Label("Whole number with slider").Help("From 0 to 100.").Min(0).Max(100).Optional().Default(10)
            )
            .Integer("port", f =>
                f.Label("Whole number without slider")
                    .Help("A port.")
                    .Min(1)
                    .Max(65535)
                    .NoSlider()
                    .Optional()
                    .Default(8080)
            )
            .Decimal("volume", f =>
                f.Label("Decimal number")
                    .Help("From 0 to 1 in steps of 0.1.")
                    .Min(0)
                    .Max(1)
                    .Step(0.1m)
                    .Optional()
                    .Default(0.5m)
            )
            .Choice("mode", f =>
                f.Label("Choice")
                    .Help("One of the options.")
                    .Option("a", "Fast")
                    .Option("b", "Slow")
                    .Optional()
                    .Default("a")
            )
            .MultiChoice("tags", f =>
                f.Label("Multiple choice")
                    .Help("A drop-down.")
                    .Option("news", "News")
                    .Option("music", "Music")
                    .Option("games", "Games")
                    .Optional()
                    .Default("news")
            )
            .MultiChoice("days", f =>
                f.Label("Multiple choice as a list")
                    .Help("All options in a list.")
                    .AsList()
                    .Option("mon", "Monday")
                    .Option("tue", "Tuesday")
                    .Option("wed", "Wednesday")
                    .Option("thu", "Thursday")
                    .Option("fri", "Friday")
                    .Option("sat", "Saturday")
                    .Option("sun", "Sunday")
                    .Option("x1", "Extra 1")
                    .Option("x2", "Extra 2")
                    .Option("x3", "Extra 3")
                    .Optional()
            )
            .Time("start", f => f.Label("Time").Help("Hours and minutes.").Optional().Default(new TimeSpan(18, 30, 0)))
            .Date("event_day", f =>
                f.Label("Date").Help("A calendar opens.").Optional().Default(new DateTime(2026, 12, 24))
            )
            .DateTime("starts_at", f =>
                f.Label("Date and time")
                    .Help("A day and a time.")
                    .Optional()
                    .Default(new DateTime(2026, 12, 24, 18, 30, 0))
            )
            .Duration("cooldown", f =>
                f.Label("Duration").Help("With days.").AllowDays().Optional().Default(new TimeSpan(1, 2, 3, 4))
            )
            .Build();
    }

    private static ConfigDefinition PagesAndGroups() =>
        ConfigBuilder
            .Create("sandbox", "pages_and_groups")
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
            )
            .Page("platforms", p =>
                p.Title("Platforms")
                    .Page("twitch", t =>
                        t.Title("Twitch")
                            .Subtitle("Chat and rewards")
                            .Group("emotes", g =>
                                g.Title("Emote handlers")
                                    .Switch("emotes_enabled", defaultOn: true)
                                    .Bool("bttv", f => f.Label("BetterTTV"))
                                    .Bool("seventv", f => f.Label("SevenTV"))
                            )
                    )
                    .Page("youtube", y =>
                        y.Title("YouTube")
                            .Subtitle("Live chat")
                            .Integer("poll", f => f.Label("Poll every (seconds)").Min(1).Max(60).Default(5))
                    )
            )
            .Build();

    private static ConfigDefinition ManyFields()
    {
        var builder = ConfigBuilder.Create("sandbox", "many_fields");
        for (int number = 1; number <= 100; number++)
        {
            string key = "text_" + number;
            string label = "Text " + number;
            builder = builder.Text(key, f => f.Label(label).Default("Value " + number));
        }

        for (int number = 1; number <= 100; number++)
        {
            string key = "number_" + number;
            string label = "Number " + number;
            builder = builder.Integer(key, f => f.Label(label).Min(0).Max(100).Default(number % 100));
        }

        return builder.Build();
    }
}
