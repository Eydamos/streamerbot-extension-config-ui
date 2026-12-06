# Saving and Conflicts

This page tells what happens when the user saves or closes the [config window](Config-Window), and what the window does
when the stored data belong to another extension.

**Since 0.5.0 (unreleased).**

## Saving

**Save** (or `Ctrl+S`) checks all fields first. If a field has an error, nothing is saved and the window goes to the
first error (see [Config Window](Config-Window#errors)). Otherwise the window writes two global variables and closes:

| Variable        | Content                                                   |
| --------------- | --------------------------------------------------------- |
| `<name>`        | The values, with the owner of the config (`$author`).     |
| `<name>_schema` | The schema, which [ConfigReader](Reading-a-Config) needs. |

`<name>` is the name of the config. The window writes the schema first and the values second. If writing the values
fails, the window puts the old schema back, so the two variables stay in step.

### When saving fails

If the host refuses to write a variable, the window stays open and shows the error at the top. The input of the user
stays, so the user can try again. The text of the message is in the language of the user. After "Details:" it shows the
text of the error as Streamer.bot gave it, so that text can be in another language.

![The message "Saving failed. The window stays open, so you can try again." at the top of the window](images/Saving-and-Conflicts/save-failed.png)

## Closing with changes

**Cancel**, `Esc` and the close button of the title bar close the window without saving. If the user changed a value
since the window opened, the window asks first:

![The dialog "Discard the changes?" with the buttons "Discard" and "Keep editing"](images/Saving-and-Conflicts/discard.png)

- **Discard** closes the window. Nothing is saved.
- **Keep editing** goes back to the form. It is the default answer, also for `Esc`.

Without changes, the window closes at once.

## Data of another extension

Each extension writes its owner into the variables of its config: `$author` is the author name and the config name of
`ConfigBuilder.Create`, for example `anna.demo`. Two extensions can choose the same name for a config. When the window
opens, it checks who owns the two variables. If one of them belongs to another extension, or holds data that the library
cannot read, the window asks before it shows the form. The dialog names the config, each variable with its owner, and
the extension that wants to write.

If the stored values are in the format of this library, the user can keep them:

![The conflict dialog with the buttons "Keep values", "Start fresh" and "Cancel"](images/Saving-and-Conflicts/conflict-keep.png)

| Button          | What it does                                                                                                           |
| --------------- | ---------------------------------------------------------------------------------------------------------------------- |
| **Keep values** | The form shows the stored values. The other extension can use the same keys with another meaning, so check them.       |
| **Start fresh** | The form shows the default values. The stored values are replaced when the user saves. The old data will be backed up. |
| **Cancel**      | Nothing changes and the window closes. It is the default answer, also for `Esc`.                                       |

If the library cannot read the stored values (plain text, JSON without `$author`), there is nothing to keep:

![The conflict dialog with the buttons "Overwrite" and "Cancel"](images/Saving-and-Conflicts/conflict-overwrite.png)

| Button        | What it does                                                               |
| ------------- | -------------------------------------------------------------------------- |
| **Overwrite** | The stored data is replaced when you save. The old data will be backed up. |
| **Cancel**    | Closes the window.                                                         |

The answer only chooses what the form shows. Nothing is written before the user saves. Then both variables get the owner
of the new extension.

### Backup of the old data

Before the window replaces values of another extension, or data that it cannot read, it saves the old content to the
variable `<name>_backup`. An earlier backup is replaced. After the save, a dialog tells where the old data are:

![The dialog "Old data saved" that names the variable of the backup](images/Saving-and-Conflicts/backup.png)

Values that the user chose to keep need no backup, because the form saved them again.

### A conflict while the window is open

The check also runs when the user saves. If another extension wrote one of the variables after the window opened, the
same dialog shows, with **Overwrite** and **Cancel** only. **Overwrite** saves the input of the form, with a backup of
the other data. **Cancel** goes back to the form and saves nothing.
