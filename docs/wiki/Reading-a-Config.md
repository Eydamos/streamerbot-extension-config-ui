# Reading a Config

Use `ConfigReader` in any action of your extension to read the saved values of a config. The reader does not need the
description. It reads the schema that was saved together with the values.

Add `ExtensionConfigUi.dll` on the **References** tab of the action, as described in
[Describing a Config](Describing-a-Config#use-it-in-an-inline-action). `ConfigReader` also uses the `CPH` object of
Streamer.bot, so the action needs no other reference.

## A first read

Give the reader the `CPH` object, the name of the config and the author name. Use the same names as in
`ConfigBuilder.Create`.

```csharp
<!-- include: ReadingAConfig.cs#reading-quickstart -->
```

The reader loads the values and the schema one time, when you create it. It keeps them as a snapshot, so two `Get` calls
in one action never show different values. Create a new reader for each run of an action. Do not keep it between runs.

The `author` parameter is optional. If you give it, the reader warns when a variable of the config belongs to someone
else (see [Warnings](#warnings)).

## Reading a field

The reader has five forms. They differ only in what they do with an **empty field**.

| Method                      | Empty field                                                       |
| --------------------------- | ----------------------------------------------------------------- |
| `Get<T>(key)`               | Throws a `ConfigEmptyValueException`.                             |
| `Get<T>(key, fallback)`     | Returns `fallback`.                                               |
| `TryGet<T>(key, out value)` | Returns `false`.                                                  |
| `GetOrNull<T>(key)`         | Returns `null`. Only for value types such as `int` or `TimeSpan`. |
| `GetStringOrNull(key)`      | Returns `null`. Only for text and choice fields.                  |

```csharp
<!-- include: ReadingAConfig.cs#reading-forms -->
```

`GetOrNull<T>` is limited to value types. It returns `T?`, for example `int?`, so you can write
`reader.GetOrNull<int>("goal") ?? 50`.

### Empty fields

A field is empty when:

- it is optional and has no default,
- it is required and has no value yet (the config was never saved, and the field has no default),
- it is in a [group](Groups-and-Pages) whose switch is off. The saved value stays in the config, but the reader does not
  return it. The switch itself stays readable (`Get<bool>("emotes_enabled")`).

A multiple choice without a selection is **not** empty. The reader returns an empty `string[]`.

### Types

| Field                                  | Types you can use                                                                                |
| -------------------------------------- | ------------------------------------------------------------------------------------------------ |
| [Integer](Integer), [Decimal](Decimal) | `long`, `int`, `short`, `byte`, `sbyte`, `ulong`, `uint`, `ushort`, `decimal`, `double`, `float` |
| [Bool](Bool) and the switch of a group | `bool`                                                                                           |
| [Text](Text), [Choice](Choice)         | `string`                                                                                         |
| [MultiChoice](MultiChoice)             | `string[]`                                                                                       |
| [Time](Time), [Duration](Duration)     | `TimeSpan`                                                                                       |
| [Date](Date), [DateTime](DateTime)     | `DateTime`                                                                                       |

A number converts only without loss:

- A value that does not fit in the target type throws a `ConfigTypeException`. For example, `Get<int>` throws for the
  value `3000000000`.
- A decimal value converts to a whole number type only if it has no fraction. `2.0` converts to `2`. `2.5` throws.
- A conversion to `double` or `float` can round.

Every other combination throws a `ConfigTypeException`, for example `Get<int>` on a text field. The reader checks the
type **before** it checks if the field is empty. A wrong type is an error in your code, so it also throws for an empty
field.

## Errors

The reader throws an exception for a mistake in your code, or when the config is not usable at all. All exceptions
derive from `ConfigException`. Messages are in English.

| Exception                   | When                                                                                                                              |
| --------------------------- | --------------------------------------------------------------------------------------------------------------------------------- |
| `ConfigNotFoundException`   | The schema is missing. Run the setup action of the extension.                                                                     |
| `ConfigKeyException`        | The key is not a field. After an update of the extension, the setup action can need to run again.                                 |
| `ConfigTypeException`       | The field cannot be read as `T`, or the value does not fit in `T`.                                                                |
| `ConfigEmptyValueException` | `Get<T>(key)` was called for an empty field.                                                                                      |
| `ConfigUnreadableException` | The host failed while it read the variables, or the schema is not usable, or the saved data needs a newer version of the library. |
| `ConfigDefinitionException` | The name of the config or the author breaks the [naming rules](Config-Errors#all-rules).                                          |

```csharp
<!-- include: ReadingAConfig.cs#reading-errors -->
```

## Warnings

A problem in the saved data does not throw. The reader uses the default of the field and adds a `ConfigWarning` to
`reader.Warnings`. It also writes each warning one time to the Streamer.bot log. A warning has a `Code`, an English
`Message` and sometimes the `Key` of the field.

```csharp
<!-- include: ReadingAConfig.cs#reading-warnings -->
```

| Code               | Meaning                                                                                                 |
| ------------------ | ------------------------------------------------------------------------------------------------------- |
| `MissingValues`    | The variable with the values does not exist yet, or a required field has no value and no default.       |
| `UnreadableValues` | The saved values are not valid JSON of this library.                                                    |
| `InvalidValue`     | A saved value has the wrong type or format, or it is not an option anymore.                             |
| `OptionRemoved`    | Options of a multiple choice that do not exist anymore were removed from the saved value.               |
| `ValueOutOfRange`  | A saved value is outside the range, the step or the selection limits of its field. The reader keeps it. |
| `VersionUnknown`   | The saved version is missing or not a valid semantic version.                                           |
| `VersionMismatch`  | The values and the schema have different versions, for example after a save that stopped.               |
| `OwnerMismatch`    | A variable of the config belongs to someone else. The reader only checks this if you give the `author`. |

The reader never writes to a variable.
