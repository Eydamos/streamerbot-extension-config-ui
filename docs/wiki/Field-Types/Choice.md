# Choice

A choice field lets the user pick one option out of several. Back to [Field Types](Field-Types).

| Method                    | Meaning                                                                                    |
| ------------------------- | ------------------------------------------------------------------------------------------ |
| `Option(value, label)`    | Adds an option with the value that is stored and its English label.                        |
| `Option(value, o => ...)` | Adds an option with labels in several languages, see [Localization](Localization#options). |
| `Default(value)`          | The option that is chosen at the start. It has to be one of the values.                    |

A choice needs at least one option. Option values must not be empty, must not start or end with a space, and must be
different from each other.

The common methods (`Label`, `Help`, `Optional`) are described in [Field Types](Field-Types#what-all-fields-share).

```csharp
<!-- include: FieldTypes/Choice.cs#basic -->
```
