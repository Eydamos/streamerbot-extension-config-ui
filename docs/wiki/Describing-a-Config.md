# Describing a Config

You describe a config in C# with a builder. The builder collects your fields, pages, groups and texts, checks them and
returns a `ConfigDefinition`: a finished, unchangeable description of the config. Nothing is stored or shown yet, the
description is what the other parts of the library work with.

This page explains the builder. The field types are in [Field Types](Field-Types), pages and groups in
[Pages and Groups](Pages-and-Groups), texts in several languages in [Localization](Localization), and the errors that
`Build()` reports in [Config Errors](Config-Errors).

## Use it in an inline action

In Streamer.bot, add `ExtensionConfigUi.dll` on the **References** tab of your C# action. Enter the **full path** of the
file (`...\Streamer.bot-x64\dlls\ExtensionConfigUi.dll`). The file name alone is not enough. The `dlls` folder is the
one from [Installation](Home#installation). Your code needs no other reference, the library uses only types from
`mscorlib` in its public API.

Then add `using ExtensionConfigUi.Api;` to your code.

## A first config

```csharp
<!-- include: DescribingAConfig.cs#quickstart -->
```

`ConfigBuilder.Create(author, name)` starts the description. Every field is added with a method named after its type
(`Text`, `Integer`, `Decimal`, `Bool`, `Choice`, ...). The first argument is the **key** of the field, the second one
describes the field. `Build()` ends the description.

### Author, config name and keys

The author, the config name and every key follow the same rules:

- lowercase letters, digits and underscores, starting with a letter (`greeting`, `emote_limit`, `v2`),
- at most 64 characters.

The config name must not end with `_schema` or `_backup`, the library keeps these names for stored data. A key can be
used only once in a config, no matter on which page or in which group it is.

These names are checked as soon as you call the method, so a mistake is reported at the line that causes it (see
[Config Errors](Config-Errors#errors-at-the-call)).

## Title and help

The config can have a title, shown as the title of the window. A field has a label and an optional help text.

```csharp
<!-- include: DescribingAConfig.cs#title-and-help -->
```

Every text has to be given at least in English. How to add other languages is described in [Localization](Localization).

## Required and optional fields

A field is **required** unless you call `Optional()`. `Default(...)` sets the value a field starts with. A field can be
required and still have no default, then the user has to fill it in.

```csharp
<!-- include: DescribingAConfig.cs#required-and-optional -->
```

Bool fields have no `Optional()`: a switch is always either on or off.

Each setting can be given once per builder. Calling `Min(1)` and `Min(2)` on the same field is an error, `Build()`
reports it.

## Version and required library version

`Version("1.2.0")` sets the version of your config as a [semantic version](https://semver.org). Raise it when you change
the config. Without the call the version is `1.0.0`.

`RequireLibrary("1.0.0")` says that the config needs at least this version of the library. With an older library, the
config window does not open (see [Showing the Config Window](Showing-the-Config-Window#library-too-old)).

```csharp
<!-- include: DescribingAConfig.cs#version-and-library -->
```

Both values must be valid semantic versions, otherwise `Build()` reports an error.
