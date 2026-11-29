# Decimal

A decimal field stores a decimal number (`decimal`). Back to [Field Types](Field-Types).

It has the same options as [Integer](Field-Types/Integer), with `decimal` values:

| Method           | Meaning                                                                      |
| ---------------- | ---------------------------------------------------------------------------- |
| `Default(value)` | The starting value.                                                          |
| `Min(value)`     | The smallest allowed value.                                                  |
| `Max(value)`     | The largest allowed value.                                                   |
| `Step(value)`    | The distance between valid values. Greater than 0.                           |
| `NoSlider()`     | Shows a number box instead of a slider. It changes only how the field looks. |

Write decimal values with the `m` suffix (`0.1m`).

```csharp
<!-- include: FieldTypes/Decimal.cs#basic -->
```
