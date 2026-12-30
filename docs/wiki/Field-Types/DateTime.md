# DateTime

A date and time field stores a local date and time without a time zone. Back to [Field Types](Field-Types).

| Method           | Meaning                             |
| ---------------- | ----------------------------------- |
| `Default(value)` | The starting date and time.         |
| `Min(value)`     | The earliest allowed date and time. |
| `Max(value)`     | The latest allowed date and time.   |

All values are a `DateTime`, `DateTime.Kind` is ignored.

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

## Dates and the language

The field shows the day in the format of the language of the user. The language comes from the display language of
Windows. English shows `12/24/2026`, German shows `24.12.2026`. The time has two number boxes for the hours and the
minutes, so its format does not change. The saved value is the same in every language.

## Examples

The screenshots show the field right after the window opens. The last one shows the open calendar.

### Minimal

Only a label. The field has a calendar for the day and boxes for the hours and the minutes.

```csharp
<!-- include: FieldTypes/DateTime.cs#plain -->
```

![Minimal](images/Field-Types/DateTime/plain.png)

### All options

A help text, `Min`, `Max`, a default and `Optional()`.

```csharp
<!-- include: FieldTypes/DateTime.cs#all-options -->
```

![All options](images/Field-Types/DateTime/all-options.png)

### Open calendar

A click on the day opens the calendar. The days of the month before and after are dimmed. The days before `Min` and
after `Max` are dimmed too, and the user cannot choose them.

```csharp
<!-- include: FieldTypes/DateTime.cs#opened -->
```

![Open calendar](images/Field-Types/DateTime/opened.png)

## Error messages

The window shows these messages below the field. `{0}` and `{1}` stand for the values of the field.

| Message                      | When it shows                                                         |
| ---------------------------- | --------------------------------------------------------------------- |
| This field is required.      | The field is required and empty.                                      |
| Must be at least {0}.        | The date and time is below `Min`, and the field has no `Max`.         |
| Must be at most {0}.         | The date and time is above `Max`, and the field has no `Min`.         |
| Must be between {0} and {1}. | The date and time is outside `Min` and `Max`, and the field has both. |
