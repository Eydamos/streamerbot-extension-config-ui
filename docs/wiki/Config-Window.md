# Config Window

The config window shows the fields of a config, so the user can edit them. This page shows how the window looks and how
the user works with it. How an action opens the window is on [Showing the Config Window](Showing-the-Config-Window). The
fields themselves are on the pages of the [Field Types](Field-Types).

**Since 0.5.0 (unreleased).**

## The parts of the window

```csharp
<!-- include: ConfigWindow.cs#overview -->
```

![The config window with four fields](images/Config-Window/overview.png)

- **Title:** The title bar shows `Title(...)` of the config. Without a title, it shows the name of the config, with each
  word starting with a capital letter.
- **Fields:** Each field shows its label, its input and its help text. A red star after the label marks a required
  field.
- **Clear button:** An optional field has a button with a cross next to its input. The button empties the field. It
  shows only while the field has a value.
- **Save and Cancel:** The buttons at the bottom. What they do, and the dialogs they can show, is on
  [Saving and Conflicts](Saving-and-Conflicts). The window can be made larger and smaller. It does not remember its
  size.

## Errors

The window checks a field when the user leaves it, and shows the error below the field. The **Save** button is always
active. If some fields have errors when the user clicks it, nothing is saved: the window shows the errors of all fields,
also of fields that the user has not touched yet, and goes to the first one. The rules and the messages are on
[Validation](Validation) and on the page of each field type.

```csharp
<!-- include: ConfigWindow.cs#with-errors -->
```

![Three required fields with the message "This field is required."](images/Config-Window/with-errors.png)

## Pages and groups

A config with pages shows a navigation at the left. A click on a page shows its fields. Groups are boxes that open and
close. A group with a switch in its head turns its fields on and off. How to describe pages and groups is on
[Pages and Groups](Pages-and-Groups).

```csharp
<!-- include: ConfigWindow.cs#pages -->
```

![The page "General" with an open group and a group with a switch](images/Config-Window/pages.png)

A page with pages below it shows a card for each of them. A click on a card opens that page.

![The page "Platforms" with a card for "Twitch" and for "YouTube"](images/Config-Window/pages-folder.png)

### Marks

The navigation, the cards and the heads of the groups show marks, so the user finds fields that need attention on other
pages and in closed groups:

| Mark                  | Meaning                                                                 |
| --------------------- | ----------------------------------------------------------------------- |
| Red symbol            | A field on this page or in this group has an error.                     |
| Badge **New**         | A field is new. The stored values do not have it yet (after an update). |
| Dot (named "Changed") | A field has a value that is different from the stored value.            |

## Messages at the top

Errors stand before warnings, and warnings before notes. A new message stands on top of its kind.

Above the fields, the window shows messages about the stored values. Examples:

- A stored value is not valid, so the field shows its default.
- An option of a stored value does not exist any more and was removed.
- The config was updated to a new version (`Version(...)`), so the user should check the new fields. A new major version
  gets a stronger message.
- The stored values come from a newer version of the config. Saving can lose values.

## Keyboard

| Key                | What it does                                                                                  |
| ------------------ | --------------------------------------------------------------------------------------------- |
| `Tab`, `Shift+Tab` | Goes to the next or the previous input.                                                       |
| `Ctrl+S`           | Saves, like the **Save** button.                                                              |
| `Esc`              | Cancels, like the **Cancel** button.                                                          |
| `Enter`            | Does nothing, so a value is not saved by accident. In a multiline text, it starts a new line. |

Each input has the label of its field as its name for screen readers, and an error is read out when it shows.

## Theme

The window uses the theme of Streamer.bot: dark or light. If the setting of Streamer.bot cannot be read, the window uses
the theme of Windows. The accent color (for example of the **Save** button) is the accent color of Windows.

The screenshots on this wiki show the dark theme. This is the same window in the light theme:

![The config window in the light theme](images/Config-Window/overview-light.png)
