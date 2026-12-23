# Duration

A duration field stores a length of time. Back to [Field Types](Field-Types).

| Method           | Meaning                           |
| ---------------- | --------------------------------- |
| `Default(value)` | The starting duration.            |
| `Min(value)`     | The shortest allowed duration.    |
| `Max(value)`     | The longest allowed duration.     |
| `AllowDays()`    | Lets the user enter days as well. |

All values are a `TimeSpan` and must not be negative.

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

## Examples

The screenshots show the field right after the window opens.

### Minimal

Only a label. The field has boxes for the hours, the minutes and the seconds.

```csharp
<!-- include: FieldTypes/Duration.cs#plain -->
```

![Minimal](images/Field-Types/Duration/plain.png)

### With days

`AllowDays()` adds a box for the days.

```csharp
<!-- include: FieldTypes/Duration.cs#with-days -->
```

![With days](images/Field-Types/Duration/with-days.png)

### All options

A help text, `Min`, `Max`, a default, `AllowDays()` and `Optional()`.

```csharp
<!-- include: FieldTypes/Duration.cs#all-options -->
```

![All options](images/Field-Types/Duration/all-options.png)

## Error messages

The window shows these messages below the field. `{0}` and `{1}` stand for the values of the field.

| Message                      | When it shows                                                    |
| ---------------------------- | ---------------------------------------------------------------- |
| This field is required.      | The field is required and empty.                                 |
| Must be at least {0}.        | The duration is below `Min`, and the field has no `Max`.         |
| Must be at most {0}.         | The duration is above `Max`, and the field has no `Min`.         |
| Must be between {0} and {1}. | The duration is outside `Min` and `Max`, and the field has both. |
