# DateTime

A date and time field stores a local date and time without a time zone. Back to [Field Types](Field-Types).

| Method           | Meaning                             |
| ---------------- | ----------------------------------- |
| `Default(value)` | The starting date and time.         |
| `Min(value)`     | The earliest allowed date and time. |
| `Max(value)`     | The latest allowed date and time.   |

All values are a `DateTime`, `DateTime.Kind` is ignored.

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

```csharp
<!-- include: FieldTypes/DateTime.cs#basic -->
```
