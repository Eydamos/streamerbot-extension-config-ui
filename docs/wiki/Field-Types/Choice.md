# Choice

A choice field lets the user pick one option out of several. Back to [Field Types](Field-Types).

| Method                    | Meaning                                                                                    |
| ------------------------- | ------------------------------------------------------------------------------------------ |
| `Option(value, label)`    | Adds an option with the value that is stored and its English label.                        |
| `Option(value, o => ...)` | Adds an option with labels in several languages, see [Localization](Localization#options). |
| `Default(value)`          | The option that is chosen at the start. It has to be one of the values.                    |

A choice needs at least one option. Option values must not be empty, must not start or end with a space, and must be
different from each other.

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

## Examples

The screenshots show the field right after the window opens. The last one shows the open list.

### Minimal

A label and two options. Without a default, no option is chosen.

```csharp
<!-- include: FieldTypes/Choice.cs#plain -->
```

![Minimal](images/Field-Types/Choice/plain.png)

### All options

A help text, an option with a German label, a default and `Optional()`. The button empties the field.

```csharp
<!-- include: FieldTypes/Choice.cs#all-options -->
```

![All options](images/Field-Types/Choice/all-options.png)

### Open list

A click on the field opens the list of the options. The chosen option has a mark.

```csharp
<!-- include: FieldTypes/Choice.cs#opened -->
```

![Open list](images/Field-Types/Choice/opened.png)

## Error messages

The window shows these messages below the field. `{0}` and `{1}` stand for the values of the field.

| Message                    | When it shows                                                                                |
| -------------------------- | -------------------------------------------------------------------------------------------- |
| This field is required.    | The field is required and empty.                                                             |
| Choose one of the options. | The stored value is not one of the options any more, for example after an update removed it. |
