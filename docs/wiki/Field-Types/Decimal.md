# Decimal

A decimal field stores a decimal number (`decimal`). Back to [Field Types](Field-Types).

It has the same options as [Integer](Integer), with `decimal` values:

| Method           | Meaning                                                                      |
| ---------------- | ---------------------------------------------------------------------------- |
| `Default(value)` | The starting value.                                                          |
| `Min(value)`     | The smallest allowed value.                                                  |
| `Max(value)`     | The largest allowed value.                                                   |
| `Step(value)`    | The distance between valid values. Greater than 0.                           |
| `NoSlider()`     | Shows a number box instead of a slider. It changes only how the field looks. |

Write decimal values with the `m` suffix (`0.1m`).

## Numbers and the language

The field reads the number in the language of the user. The decimal separator depends on the language: German uses a
comma (`0,5`), English uses a point (`0.5`). In German, `0.5` is an error. Separators for thousands are not allowed in a
decimal number, because the point of the thousands and the decimal point of English look the same. The saved value is
the same in every language. See [Validation](Validation#numbers).

## Examples

The screenshots show the field right after the window opens.

### Minimal

Only a label. Without limits, the field is a number box.

```csharp
<!-- include: FieldTypes/Decimal.cs#plain -->
```

![Minimal](images/Field-Types/Decimal/plain.png)

### Only a minimum

`Min` alone shows a number box. The minimum is checked when the user leaves the field.

```csharp
<!-- include: FieldTypes/Decimal.cs#min-only -->
```

![Only a minimum](images/Field-Types/Decimal/min-only.png)

### Only a maximum

`Max` alone shows a number box.

```csharp
<!-- include: FieldTypes/Decimal.cs#max-only -->
```

![Only a maximum](images/Field-Types/Decimal/max-only.png)

### Only a step

`Step` alone shows a number box. The step is counted from 0.

```csharp
<!-- include: FieldTypes/Decimal.cs#step-only -->
```

![Only a step](images/Field-Types/Decimal/step-only.png)

### Minimum and step

The step is counted from the minimum.

```csharp
<!-- include: FieldTypes/Decimal.cs#min-and-step -->
```

![Minimum and step](images/Field-Types/Decimal/min-and-step.png)

### Minimum and maximum

With both limits, a slider shows next to the number box.

```csharp
<!-- include: FieldTypes/Decimal.cs#min-and-max -->
```

![Minimum and maximum](images/Field-Types/Decimal/min-and-max.png)

### Minimum, maximum and step

The slider moves in steps.

```csharp
<!-- include: FieldTypes/Decimal.cs#min-max-and-step -->
```

![Minimum, maximum and step](images/Field-Types/Decimal/min-max-and-step.png)

### Minimum and maximum without a slider

`NoSlider()` shows only the number box, for example for a large range.

```csharp
<!-- include: FieldTypes/Decimal.cs#min-max-no-slider -->
```

![Minimum and maximum without a slider](images/Field-Types/Decimal/min-max-no-slider.png)

### All options

A help text, a default, a step and `Optional()`. The button next to the number box empties the field.

```csharp
<!-- include: FieldTypes/Decimal.cs#all-options -->
```

![All options](images/Field-Types/Decimal/all-options.png)

### All options without a slider

The same with `NoSlider()`.

```csharp
<!-- include: FieldTypes/Decimal.cs#all-options-no-slider -->
```

![All options without a slider](images/Field-Types/Decimal/all-options-no-slider.png)

## Error messages

The window shows these messages below the field. `{0}` and `{1}` stand for the values of the field.

| Message                                  | When it shows                                                                                   |
| ---------------------------------------- | ----------------------------------------------------------------------------------------------- |
| This field is required.                  | The field is required and empty.                                                                |
| Invalid number.                          | The input is not a number in the language of the user, for example `0.5` in German.             |
| Must be at least {0}.                    | The value is below `Min`, and the field has no `Max`.                                           |
| Must be at most {0}.                     | The value is above `Max`, and the field has no `Min`.                                           |
| Must be between {0} and {1}.             | The value is outside `Min` and `Max`, and the field has both.                                   |
| Must fit the step {0}, counted from {1}. | The value is not `Min` (or 0 without a minimum) plus a whole number of steps. Only with `Step`. |
