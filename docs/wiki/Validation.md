# Validation

The config window checks what the user types against the rules of each field. This page lists the rules, so you know
what to expect when you set a minimum, a maximum or a step.

**Since 0.5.0 (unreleased).**

## When the window checks

- A field shows its error when the user leaves it.
- The **Save** button is always active. If you click it and some fields have errors, nothing is saved. The window marks
  all fields with errors, also fields that the user has not touched yet, and goes to the first one.
- A stored value that breaks a rule (for example a value outside the range after you changed the range) is marked as an
  error when the window opens.
- Fields in a group whose switch is off are not checked, also not when they are required. See
  [Pages and Groups](Pages-and-Groups).

## Rules for each type of field

A required field must have a value. A limit (minimum, maximum, step) is always inclusive.

| Field                                  | Rules                                                                                                                                  |
| -------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------- |
| [Text](Text)                           | A required text must not be empty. A text with only spaces is empty.                                                                   |
| [Integer](Integer), [Decimal](Decimal) | The input must be a number. It must be inside the minimum and the maximum, and it must fit the step.                                   |
| [Bool](Bool)                           | None.                                                                                                                                  |
| [Choice](Choice)                       | The value must be one of the options.                                                                                                  |
| [MultiChoice](MultiChoice)             | A required field needs at least one option. If options are chosen, their number must be inside `MinSelected` and `MaxSelected`.        |
| [Time](Time)                           | The time must be inside the minimum and the maximum.                                                                                   |
| [Date](Date)                           | The day must be inside the minimum and the maximum. The time of day does not count.                                                    |
| [DateTime](DateTime)                   | The date and time must be inside the minimum and the maximum.                                                                          |
| [Duration](Duration)                   | The duration must be inside the minimum and the maximum. Minutes and seconds go from 0 to 59. With `AllowDays`, hours go from 0 to 23. |

### The step

The step is counted from the minimum. If there is no minimum, it is counted from 0. A field with minimum `1` and step
`3` accepts `1`, `4`, `7` and so on. The check only applies if you set a step yourself.

### Messages

If a field has both a minimum and a maximum, the message names both ("Must be between 5 and 10."). If it has only one
limit, the message names that limit.

## Numbers

The window reads numbers in the language of the user. In German, `0,5` is a valid decimal number and `0.5` is an error.
This prevents a wrong value that nobody notices. The saved value is always the same, whatever the language.

- **Decimal numbers** do not accept separators for thousands.
- **Whole numbers** accept separators for thousands: `1.000` in German and `1,000` in English both mean 1000. The window
  saves 1000 and shows the number without the separator. The groups must be correct. `1.00` is an error.
