# Text

A text field stores a string. Back to [Field Types](Field-Types).

| Method             | Meaning                                                                |
| ------------------ | ---------------------------------------------------------------------- |
| `Default(text)`    | The starting text. It is trimmed and must not be empty or only spaces. |
| `Multiline(lines)` | Shows a larger input with that many lines. At least 1.                 |

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

```csharp
<!-- include: FieldTypes/Text.cs#basic -->
```
