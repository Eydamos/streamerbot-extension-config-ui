# Text

A text field stores a string. Back to [Field Types](Field-Types).

| Method             | Meaning                                                                |
| ------------------ | ---------------------------------------------------------------------- |
| `Default(text)`    | The starting text. It is trimmed and must not be empty or only spaces. |
| `Multiline(lines)` | Shows a larger input with that many lines. At least 1.                 |

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

## Examples

The screenshots show the field right after the window opens.

### Minimal

Only a label. The field is required, so the label has a red star.

```csharp
<!-- include: FieldTypes/Text.cs#plain -->
```

![Minimal](images/Field-Types/Text/plain.png)

### All options

A help text, a default and `Optional()`. An optional field has a button that empties it.

```csharp
<!-- include: FieldTypes/Text.cs#all-options -->
```

![All options](images/Field-Types/Text/all-options.png)

### Several lines

`Multiline(4)` shows an input with four lines. It grows with the text and then scrolls.

```csharp
<!-- include: FieldTypes/Text.cs#multiline -->
```

![Several lines](images/Field-Types/Text/multiline.png)

## Error messages

The window shows these messages below the field. `{0}` and `{1}` stand for the values of the field.

| Message                 | When it shows                    |
| ----------------------- | -------------------------------- |
| This field is required. | The field is required and empty. |
