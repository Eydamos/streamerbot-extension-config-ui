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

```csharp
<!-- include: FieldTypes/MultiChoice.cs#basic -->
```
