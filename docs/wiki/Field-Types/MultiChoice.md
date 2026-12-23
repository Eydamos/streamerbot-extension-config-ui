# MultiChoice

A multi choice field lets the user pick several options out of a list. Back to [Field Types](Field-Types).

| Method                    | Meaning                                                                               |
| ------------------------- | ------------------------------------------------------------------------------------- |
| `Option(value, label)`    | Adds an option, like in [Choice](Choice).                                             |
| `Option(value, o => ...)` | Adds an option with labels in several languages.                                      |
| `Default(values)`         | The options that are chosen at the start. `Default()` without values chooses nothing. |
| `MinSelected(count)`      | The fewest options the user has to choose.                                            |
| `MaxSelected(count)`      | The most options the user may choose.                                                 |
| `AsList()`                | Shows a list instead of checkboxes.                                                   |

The limits must not be negative and not greater than the number of options, and the default must follow them. A required
multi choice needs at least one chosen option, so `MinSelected(0)` is only valid together with `Optional()`.

## Examples

The screenshots show the field right after the window opens. The last one shows the open drop-down.

### Minimal

A label and two options. The closed field shows how many options are chosen.

```csharp
<!-- include: FieldTypes/MultiChoice.cs#plain -->
```

![Minimal](images/Field-Types/MultiChoice/plain.png)

### All options

A help text, a German label, two defaults, `MinSelected`, `MaxSelected` and `Optional()`.

```csharp
<!-- include: FieldTypes/MultiChoice.cs#all-options -->
```

![All options](images/Field-Types/MultiChoice/all-options.png)

### List

`AsList()` shows all options as check boxes, without a drop-down.

```csharp
<!-- include: FieldTypes/MultiChoice.cs#list -->
```

![List](images/Field-Types/MultiChoice/list.png)

### List with all options

With 8 or more options, a search box shows above the options. The list scrolls when it is long.

```csharp
<!-- include: FieldTypes/MultiChoice.cs#list-all-options -->
```

![List with all options](images/Field-Types/MultiChoice/list-all-options.png)

### Open drop-down

A click on the field opens the options. With 8 or more options, the drop-down has a search box.

```csharp
<!-- include: FieldTypes/MultiChoice.cs#opened -->
```

![Open drop-down](images/Field-Types/MultiChoice/opened.png)

## Error messages

The window shows these messages below the field. `{0}` and `{1}` stand for the values of the field.

| Message                    | When it shows                                                                              |
| -------------------------- | ------------------------------------------------------------------------------------------ |
| This field is required.    | The field is required and no option is chosen.                                             |
| Select at least {0}.       | Fewer options than `MinSelected` are chosen.                                               |
| Select at most {0}.        | More options than `MaxSelected` are chosen.                                                |
| Choose one of the options. | A stored value is not one of the options any more, for example after an update removed it. |
