# Config Errors

A description can break rules. The library reports this with a `ConfigDefinitionException` that lists **all** problems
it found, so you can fix them in one go. Both `Build()` and the builder methods throw it. The exceptions are in the
namespace `ExtensionConfigUi.Api.Exceptions`.

## Reading the problems

`ConfigDefinitionException` has a `Problems` list. Each `ConfigProblem` has a `Key` (the key of the field, page or group
with the problem, or `null` for a problem of the config itself) and an English `Message`.

```csharp
<!-- include: ConfigErrors.cs#handling-errors -->
```

The message of the exception shows all problems, one per line:

```csharp
<!-- include: ConfigErrors.cs#collected-problems -->
```

```text
Config definition is invalid (3 problems):
- [goal] The minimum is greater than the maximum.
- [goal] The default is outside the range of the minimum and the maximum.
- [mode] The field needs at least one option.
```

The problems are in a stable order: first the ones of the config itself, then page by page and field by field in the
order you defined them.

`ConfigDefinitionException` derives from `ConfigException`, the base class of the library's exceptions, so one `catch`
for it also covers the errors of the reader (see [Reading a Config](Reading-a-Config#errors)).

## Errors at the call

The names of the author, of the config and of all keys are checked when you call the method. The exception then holds
exactly one problem:

```csharp
<!-- include: ConfigErrors.cs#invalid-key -->
```

```text
Config definition is invalid (1 problem):
- [Enabled] The key 'Enabled' is invalid. It must start with a lowercase letter and contain only lowercase letters, digits and underscores.
```

A `null` argument throws an `ArgumentNullException`.

## All rules

| Area         | Rule                                                                                                                                           |
| ------------ | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| Names        | Author, config name and keys use lowercase letters, digits and underscores, start with a letter, and have at most 64 characters.               |
| Names        | The config name must not end with `_schema` or `_backup`.                                                                                      |
| Names        | Every key is used only once in the config.                                                                                                     |
| Config       | The config is not empty.                                                                                                                       |
| Config       | `Version` and `RequireLibrary` are valid semantic versions.                                                                                    |
| Config       | A setting such as `Version`, `Min` or `Default` is set only once per builder.                                                                  |
| Texts        | Every text has an English version.                                                                                                             |
| Texts        | No text is empty, in any language.                                                                                                             |
| Texts        | A language code is valid (`de`, `de-CH`) and is given only once per text.                                                                      |
| Pages        | Pages are nested at most two levels deep.                                                                                                      |
| Pages        | A page is not empty and holds either pages or fields and groups.                                                                               |
| Pages        | Only a page inside another page has a subtitle.                                                                                                |
| Pages        | The top level holds either pages or fields and groups.                                                                                         |
| Groups       | A group has at least one field.                                                                                                                |
| Text         | The default is not empty and not only spaces. `Multiline` has at least 1 line.                                                                 |
| Numbers      | `Step` is greater than 0, `Min` is not greater than `Max`.                                                                                     |
| Numbers      | The default is inside `Min` and `Max` and fits the step grid (`Min`, or 0 without a minimum, plus whole steps).                                |
| Choices      | A choice has at least one option. Option values are not empty, have no space at the start or end, and are unique.                              |
| Choices      | The default is one of the option values.                                                                                                       |
| Multi choice | `MinSelected` and `MaxSelected` are not negative, not greater than the number of options, and `MinSelected` is not greater than `MaxSelected`. |
| Multi choice | The default lists no option twice and has between the minimum and the maximum options.                                                         |
| Multi choice | A required multi choice has a minimum of at least 1.                                                                                           |
| Time         | Times are from 00:00 to 23:59 and in whole minutes. `Min` is not greater than `Max`, the default is between them.                              |
| Date         | `Min` is not greater than `Max`, the default is between them.                                                                                  |
| Duration     | Durations are not negative. `Min` is not greater than `Max`, the default is between them.                                                      |
