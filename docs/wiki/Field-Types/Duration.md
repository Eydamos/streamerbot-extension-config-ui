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

```csharp
<!-- include: FieldTypes/Duration.cs#basic -->
```
