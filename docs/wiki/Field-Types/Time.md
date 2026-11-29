# Time

A time field stores a time of day. Back to [Field Types](Field-Types).

| Method           | Meaning                    |
| ---------------- | -------------------------- |
| `Default(value)` | The starting time.         |
| `Min(value)`     | The earliest allowed time. |
| `Max(value)`     | The latest allowed time.   |

All values are a `TimeSpan` from `00:00` to `23:59` in whole minutes. Seconds are not supported.

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

```csharp
<!-- include: FieldTypes/Time.cs#basic -->
```
