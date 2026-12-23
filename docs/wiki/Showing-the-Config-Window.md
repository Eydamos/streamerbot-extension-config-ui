# Showing the Config Window

Use `ConfigUi.Show` to open the [config window](Config-Window) from an action. The user edits the values, and the window
saves them. Then `Show` tells your action what happened.

**Since 0.5.0 (unreleased).**

Add `ExtensionConfigUi.dll` on the **References** tab of the action, as described in
[Describing a Config](Describing-a-Config#use-it-in-an-inline-action).

## A first window

Build the description, then give it to `ConfigUi.Show` together with the `CPH` object of the action:

```csharp
<!-- include: ShowingTheConfigWindow.cs#show-quickstart -->
```

`Show` opens the window and waits until the user closes it. The action continues only after that. While the window is
open, the main window of Streamer.bot is locked.

Call `Show` only from an action that the user starts by hand, for example with the **Test Trigger** of the action. Do
not call it from an action that an event starts, such as a chat message or a timer.

The window uses the language of Windows (see [Localization](Localization)) and the theme of Streamer.bot (see
[Config Window](Config-Window#theme)).

## The result

`Show` returns a `ConfigUiResult` (namespace `ExtensionConfigUi.Api.Results`). `Status` tells how the window ended:

| Status          | Meaning                                                                                                                                                    |
| --------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Saved`         | The user saved. `IsSaved` is `true`.                                                                                                                       |
| `Cancelled`     | The user closed the window without saving.                                                                                                                 |
| `Conflict`      | The variables belong to another extension, and the user cancelled the dialog (see [Saving and Conflicts](Saving-and-Conflicts#data-of-another-extension)). |
| `LibraryTooOld` | The installed library is too old for the config (see [below](#library-too-old)).                                                                           |
| `Failed`        | Reading failed, the last save failed, or the window could not be shown. `Message` tells why.                                                               |

```csharp
<!-- include: ShowingTheConfigWindow.cs#show-result -->
```

| Property           | Content                                                                                        |
| ------------------ | ---------------------------------------------------------------------------------------------- |
| `Message`          | The reason for `Conflict`, `LibraryTooOld` and `Failed`. `null` for `Saved` and `Cancelled`.   |
| `Warnings`         | The warnings of reading and saving, the same as for [ConfigReader](Reading-a-Config#warnings). |
| `Conflicts`        | For `Conflict`: each variable with its stored owner (`StoredAuthor`) and the new owner.        |
| `InstalledVersion` | For `LibraryTooOld`: the version of the installed library.                                     |
| `RequiredVersion`  | For `LibraryTooOld`: the version that the config needs.                                        |

`Show` throws an `ArgumentNullException` only when an argument is `null`. All other problems are a status. A save that
worked stays `Saved`, also if the window has an error after the save. The warnings in the result and an error of the
window are also in the log of Streamer.bot.

## Library too old

A config can need a newer version of the library with `RequireLibrary` (see
[Describing a Config](Describing-a-Config#version-and-required-library-version)). If the installed library is older,
`Show` reads nothing and shows this message instead of the config window:

![The message "Update needed" with the installed and the required version](images/Showing-the-Config-Window/library-too-old.png)

The status is then `LibraryTooOld`. The check follows [semantic versioning](https://semver.org): a pre-release such as
`0.5.0-alpha.1` is older than `0.5.0`.

The same status comes when the stored values have a format that is newer than the installed library, for example because
a newer version of the library saved them. `RequiredVersion` is then the format, for example `format 2.0.0`.

## When the config cannot be opened

If the stored data cannot be read, or the window cannot be shown, `Show` does not leave the user with nothing. It shows
a small window with the title "The configuration could not be opened" and the reason. The status is then `Failed`, and
`Message` holds the same reason in English. The window shows the reason in the language of Windows. An error text from
Streamer.bot is not translated.

![The message "The configuration could not be opened" with the reason](images/Showing-the-Config-Window/config-error.png)

`Show` shows no such window in these cases:

- The user cancelled a dialog (status `Conflict` or `Cancelled`). The user made that choice.
- A save failed. The config window stays open and shows the error, so the user can try again.

## The main window of Streamer.bot

The config window is a dialog of the main window of Streamer.bot. The main window is locked until the config window
closes, so the user cannot start the same action a second time.

- Two actions that start in other ways can open two config windows at the same time. When the first one closes, the main
  window is unlocked, also if the second one is still open.
- If the library cannot find the main window, the config window opens without it and nothing is locked. The log of
  Streamer.bot then shows a warning.
