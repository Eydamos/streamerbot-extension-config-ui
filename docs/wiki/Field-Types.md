# Field Types

Every field type has a method on the builder (`Text`, `Integer`, ...). All of them take a key and a lambda that
describes the field. Each type has its own page with all its options and examples.

| Type                                   | Stores                        | Use it for               |
| -------------------------------------- | ----------------------------- | ------------------------ |
| [Text](Field-Types/Text)               | a string                      | names, messages, URLs    |
| [Integer](Field-Types/Integer)         | a whole number (`long`)       | counts, limits, points   |
| [Decimal](Field-Types/Decimal)         | a decimal number (`decimal`)  | volumes, factors, prices |
| [Bool](Field-Types/Bool)               | on or off                     | switches                 |
| [Choice](Field-Types/Choice)           | one option out of several     | modes, presets           |
| [MultiChoice](Field-Types/MultiChoice) | several options out of a list | tags, enabled platforms  |
| [Time](Field-Types/Time)               | a time of day                 | a start time             |
| [Date](Field-Types/Date)               | a date without a time         | an event day             |
| [DateTime](Field-Types/DateTime)       | a local date and time         | a launch moment          |
| [Duration](Field-Types/Duration)       | a length of time              | cooldowns, timers        |

## What all fields share

| Method           | Meaning                                                                                  |
| ---------------- | ---------------------------------------------------------------------------------------- |
| `Label(text)`    | The name of the field. Required, English. Other languages: [Localization](Localization). |
| `Help(text)`     | An optional help text.                                                                   |
| `Optional()`     | The field may stay empty. Not available for `Bool`.                                      |
| `Default(value)` | The value the field starts with. The type depends on the field.                          |

Without `Optional()` a field is required. See [Describing a Config](Describing-a-Config#required-and-optional-fields).

For all types with `Min` and `Max`, the minimum must not be greater than the maximum and the default must be inside the
range (`Min` and `Max` themselves are allowed). All rules and the problems they report are in
[Config Errors](Config-Errors).
