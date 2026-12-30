# Time

A time field stores a time of day. Back to [Field Types](Field-Types).

| Method           | Meaning                    |
| ---------------- | -------------------------- |
| `Default(value)` | The starting time.         |
| `Min(value)`     | The earliest allowed time. |
| `Max(value)`     | The latest allowed time.   |

All values are a `TimeSpan` from `00:00` to `23:59` in whole minutes. Seconds are not supported.

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

## Examples

The screenshots show the field right after the window opens.

### Minimal

Only a label. The field has a box for the hours and a box for the minutes.

```csharp
<!-- include: FieldTypes/Time.cs#plain -->
```

![Minimal](images/Field-Types/Time/plain.png)

### All options

A help text, `Min`, `Max`, a default and `Optional()`.

```csharp
<!-- include: FieldTypes/Time.cs#all-options -->
```

![All options](images/Field-Types/Time/all-options.png)

## Error messages

The window shows these messages below the field. `{0}` and `{1}` stand for the values of the field.

| Message                      | When it shows                                                |
| ---------------------------- | ------------------------------------------------------------ |
| This field is required.      | The field is required and empty.                             |
| Must be at least {0}.        | The time is below `Min`, and the field has no `Max`.         |
| Must be at most {0}.         | The time is above `Max`, and the field has no `Min`.         |
| Must be between {0} and {1}. | The time is outside `Min` and `Max`, and the field has both. |
