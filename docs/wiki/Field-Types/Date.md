# Date

A date field stores a date without a time. Back to [Field Types](Field-Types).

| Method           | Meaning                    |
| ---------------- | -------------------------- |
| `Default(value)` | The starting date.         |
| `Min(value)`     | The earliest allowed date. |
| `Max(value)`     | The latest allowed date.   |

All values are a `DateTime`. The time part is dropped and `DateTime.Kind` is ignored.

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

## Dates and the language

The field shows the date in the format of the language of the user. The language comes from the display language of
Windows. English shows `12/24/2026`, German shows `24.12.2026`. The saved value is the same in every language.

## Examples

The screenshots show the field right after the window opens. The last one shows the open calendar.

### Minimal

Only a label. A click on the field opens a calendar.

```csharp
<!-- include: FieldTypes/Date.cs#plain -->
```

![Minimal](images/Field-Types/Date/plain.png)

### All options

A help text, `Min`, `Max`, a default and `Optional()`.

```csharp
<!-- include: FieldTypes/Date.cs#all-options -->
```

![All options](images/Field-Types/Date/all-options.png)

### Open calendar

The calendar shows the month of the chosen day and marks that day. The days of the month before and after are dimmed.
The days before `Min` and after `Max` are dimmed too, and the user cannot choose them.

```csharp
<!-- include: FieldTypes/Date.cs#opened -->
```

![Open calendar](images/Field-Types/Date/opened.png)

## Error messages

The window shows these messages below the field. `{0}` and `{1}` stand for the values of the field.

| Message                      | When it shows                                               |
| ---------------------------- | ----------------------------------------------------------- |
| This field is required.      | The field is required and empty.                            |
| Must be at least {0}.        | The day is below `Min`, and the field has no `Max`.         |
| Must be at most {0}.         | The day is above `Max`, and the field has no `Min`.         |
| Must be between {0} and {1}. | The day is outside `Min` and `Max`, and the field has both. |
