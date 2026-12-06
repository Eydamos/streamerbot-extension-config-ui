# Streamer.bot Config UI

A small library for [Streamer.bot](https://streamer.bot) that gives extensions an easy way to open a configuration UI.
Complex configurations become simple to edit for end users, and the resulting configuration is stored as JSON in a
global variable.

> **Status:** Early development. This wiki grows together with the library and only describes what already exists.

## Installation

1. Download the latest `ExtensionConfigUi.dll` from the
   [Releases](https://github.com/Eydamos/streamerbot-extension-config-ui/releases) page.
2. Copy it into the `dlls` folder inside your Streamer.bot directory. If the folder does not exist, create it.
3. Restart Streamer.bot.

The library needs **Streamer.bot 1.0.7 or newer**.

## Describing a config

1. [Describing a Config](Describing-a-Config): the builder, required and optional fields, versions.
2. [Field Types](Field-Types): every type of field with an example.
3. [Pages and Groups](Pages-and-Groups): organize a bigger config.
4. [Localization](Localization): texts in several languages.
5. [Config Errors](Config-Errors): the errors `Build()` reports and all rules it checks.
6. [Validation](Validation): the rules that the config window applies to the input of the user.

## The config window

[Showing the Config Window](Showing-the-Config-Window): open the window from an action with `ConfigUi.Show`, and the
result that it returns.

[Config Window](Config-Window): how the window looks, its errors, pages, marks, messages, keys and theme.

[Saving and Conflicts](Saving-and-Conflicts): what saving writes, the dialog for unsaved changes, and the dialog for
data of another extension.

## Reading a config

[Reading a Config](Reading-a-Config): read the saved values in any action with `ConfigReader`, with the errors and
warnings it reports.

## Contributing to this wiki

The pages are written in `docs/wiki` in the
[repository](https://github.com/Eydamos/streamerbot-extension-config-ui/tree/master/docs/wiki) and copied to this wiki
automatically on every merge to `master`. Never edit the wiki directly on GitHub, the next sync overwrites it. The rules
for writing pages are in the
[`README.md` of that folder](https://github.com/Eydamos/streamerbot-extension-config-ui/blob/master/docs/wiki/README.md).
