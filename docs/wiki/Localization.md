# Localization

Every text of a config can be given in several languages: the title of the config, titles and subtitles of pages and
groups, labels and help texts of fields, and labels of options.

## How it works

Every method that takes a text has a second overload with a language code in front.

```csharp
<!-- include: Localization.cs#texts -->
```

- The call without a language sets the **English** text. English is required for every text, it is the fallback.
- A language is a code such as `de` or `de-CH`. The spelling is normalized (`de-ch` and `de_CH` become `de-CH`). An
  invalid code is an error.
- A text must not be empty in any language.
- Giving the same language twice for the same text is an error.

## Options

The label of an option in a choice or multi choice is given with a lambda, with the same `Label` overloads:

```csharp
<!-- include: Localization.cs#options -->
```

The `value` of an option is not a text. It is stored as it is and is the same in all languages.
