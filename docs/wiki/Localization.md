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

## Texts of the library

The library also has texts of its own, for example the buttons and messages of the config window. They are not part of
your config. The library shows them in the Windows display language.

- **Since 0.5.0 (unreleased):** English and German are included.
- If the library has no text in the display language, it shows the English text. For example, a user with French Windows
  sees English texts.
- The language comes from the Windows display language (`de-DE` and `de-AT` both use German). Your own texts follow the
  same rule. The language of a config and the language of the window can be different if only one of them has the
  display language.
- You can add a language to the library. See the section "Texts and translations" in
  [CONTRIBUTING.md](https://github.com/Eydamos/streamerbot-extension-config-ui/blob/master/CONTRIBUTING.md).
