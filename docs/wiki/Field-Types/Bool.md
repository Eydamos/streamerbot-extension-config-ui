# Bool

A bool field is a switch with the values on and off. Back to [Field Types](Field-Types).

| Method           | Meaning                                               |
| ---------------- | ----------------------------------------------------- |
| `Default(value)` | `true` starts it on. Without a default it starts off. |
| `AsCheckbox()`   | Shows a checkbox instead of a toggle switch.          |

A bool field is always either on or off, so it has no `Optional()`. `Label` and `Help` are described in
[Field Types](Field-Types#what-all-fields-share).

## Examples

The screenshots show the field right after the window opens.

### Minimal

Only a label. The field is a toggle at the right edge.

```csharp
<!-- include: FieldTypes/Bool.cs#plain -->
```

![Minimal](images/Field-Types/Bool/plain.png)

### All options

A help text and `Default(true)`.

```csharp
<!-- include: FieldTypes/Bool.cs#all-options -->
```

![All options](images/Field-Types/Bool/all-options.png)

### Check box

`AsCheckbox()` shows a check box in front of the label.

```csharp
<!-- include: FieldTypes/Bool.cs#checkbox -->
```

![Check box](images/Field-Types/Bool/checkbox.png)

### Check box with all options

A check box with a help text and `Default(true)`.

```csharp
<!-- include: FieldTypes/Bool.cs#checkbox-all-options -->
```

![Check box with all options](images/Field-Types/Bool/checkbox-all-options.png)

## Error messages

A bool field has no error messages. It is always on or off.
