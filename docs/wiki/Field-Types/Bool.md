# Bool

A bool field is a switch with the values on and off. Back to [Field Types](Field-Types).

| Method           | Meaning                                               |
| ---------------- | ----------------------------------------------------- |
| `Default(value)` | `true` starts it on. Without a default it starts off. |
| `AsCheckbox()`   | Shows a checkbox instead of a toggle switch.          |

A bool field is always either on or off, so it has no `Optional()`. `Label` and `Help` are described in
[Field Types](Field-Types#what-all-fields-share).

```csharp
<!-- include: FieldTypes/Bool.cs#basic -->
```
