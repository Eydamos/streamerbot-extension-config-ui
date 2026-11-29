# Integer

An integer field stores a whole number (`long`). Back to [Field Types](Field-Types).

| Method           | Meaning                                                                      |
| ---------------- | ---------------------------------------------------------------------------- |
| `Default(value)` | The starting value.                                                          |
| `Min(value)`     | The smallest allowed value.                                                  |
| `Max(value)`     | The largest allowed value.                                                   |
| `Step(value)`    | The distance between valid values. Greater than 0.                           |
| `NoSlider()`     | Shows a number box instead of a slider. It changes only how the field looks. |

The valid values are the minimum (or `0` without a minimum) plus a whole number of steps, and a default has to fit that.
With a minimum and a maximum the field is shown as a slider unless you call `NoSlider()`.

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

```csharp
<!-- include: FieldTypes/Integer.cs#basic -->
```
