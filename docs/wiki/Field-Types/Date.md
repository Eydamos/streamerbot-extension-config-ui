# Date

A date field stores a date without a time. Back to [Field Types](Field-Types).

| Method           | Meaning                    |
| ---------------- | -------------------------- |
| `Default(value)` | The starting date.         |
| `Min(value)`     | The earliest allowed date. |
| `Max(value)`     | The latest allowed date.   |

All values are a `DateTime`. The time part is dropped and `DateTime.Kind` is ignored.

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

```csharp
<!-- include: FieldTypes/Date.cs#basic -->
```
