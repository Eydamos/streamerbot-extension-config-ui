# Contributing

Thanks for your interest in contributing! Contributions are welcome. The code can be edited on any platform, but
building and running requires Windows because the project uses WPF and Streamer.bot itself is Windows-only. Line endings
are normalized via `.gitattributes`.

## Getting started

1. Fork and clone the repository.
2. Build it as described in the [README](README.md#building-from-source) (the .NET SDK version is pinned in
   `global.json`).
3. Create a branch, make your change and run `dotnet build` and `dotnet test`. The build treats code analysis warnings
   as errors.
4. Format your changes with `scripts/format.sh`.
5. Open a pull request. Its title has to follow [Conventional Commits](#commit-messages). The pull request template
   lists what to check. For bugs and feature ideas, please open an issue first using the issue templates.

## AI-assisted development (Claude Code)

The repository includes project-level rules in [`AGENTS.md`](AGENTS.md) and preconfigured plugins in
[`.claude/settings.json`](.claude/settings.json) (`superpowers`, `dotnet-skills`, and `ponytail`).

- When you open the repository in Claude Code, accept the prompt to enable the repository plugins so AI-assisted edits
  follow the same TDD, formatting, and architecture rules.
- Treat AI-generated code like any other contribution: verify that `scripts/format.sh`, `dotnet build`, `dotnet test`,
  and the 90% coverage threshold pass before opening a pull request.

## Code coverage

CI collects code coverage with [coverlet](https://github.com/coverlet-coverage/coverlet) and **fails the build if the
total line or branch coverage is below 90%**. The threshold is configured in `ExtensionConfigUi.Tests.csproj`. A summary
is shown on the workflow run page, and the full HTML report is attached to the run as the `coverage-report` artifact. To
check coverage and create the report locally:

```
dotnet test -p:CollectCoverage=true -p:CoverletOutput=../TestResults/
dotnet tool run reportgenerator -reports:"TestResults/coverage.cobertura.xml" -targetdir:coveragereport
```

The report is written to `coveragereport/index.html`.

The code of the config window (the namespace `ExtensionConfigUi.Ui`) is not part of the measurement, because a window
cannot be unit-tested. This is only fair if the window code holds no logic: all logic is in the view models
(`ExtensionConfigUi.ViewModels`), where the tests cover it. A test (`UiBoundaryTests`) checks that the window code does
not use the storage, the variables or the values.

## Sandbox

The sandbox is a small program that opens the config window without Streamer.bot. Use it to try a change in the window
and to make the screenshots for the wiki:

```
dotnet run --project ExtensionConfigUi.Sandbox
```

It shows a list of sample configs (`ExtensionConfigUi.Sandbox/Samples`). The values that you save stay in memory until
you close the sandbox. To add a sample, add a method to `SampleCatalog` that builds a config with the public API and a
line in the list.

The sandbox uses the language and the theme of Windows. Two options change them for the windows that the sandbox opens:

```
dotnet run --project ExtensionConfigUi.Sandbox -- --culture de-DE --theme light
```

| Option                | Value                                                                               |
| --------------------- | ----------------------------------------------------------------------------------- |
| `--culture <name>`    | The language of the texts and the format of numbers and dates, for example `de-DE`. |
| `--theme dark\|light` | The theme of the windows.                                                           |

The sandbox has a real WPF application. Streamer.bot has none for an action, so the window behaves a little different
there (for example the theme comes from the library, not from the application). Test a change in the window also in
Streamer.bot before a release.

### Manual test before a release

The window cannot be unit-tested, so do this test before each release. Do all steps three times:

1. Dark theme and English: `--theme dark --culture en-US`.
2. Light theme and German: `--theme light --culture de-DE`.
3. High contrast: set a contrast theme in Windows (Settings, Accessibility, Contrast themes) and start the sandbox
   without options.

Steps:

- [ ] Open each sample. All labels, controls and help texts show fully, nothing is cut off or on top of other things.
- [ ] All texts are readable, also the disabled fields in a group with the switch off.
- [ ] In "All field types", type a wrong value in each field and leave the field. The error shows below the field.
- [ ] Click "Save" with errors. All errors show, and the window goes to the first error. The window stays open.
- [ ] Correct the values and save. The window closes. Open the sample again. The window shows the saved values.
- [ ] Numbers and dates use the format of the language (German: `1,5` and `24.12.2026`, English: `1.5` and
      `12/24/2026`).
- [ ] The buttons, the error messages and the notices are in the language of the run. Write down each text of Wpf.Ui
      that is not in this language.
- [ ] In "Pages and groups", open each page, each folder and each group. A group with the switch off disables its
      fields. A closed group and a folder show the marks of their fields (error, new, changed).
- [ ] The Tab key goes through the fields in their order, then to "Save" and "Cancel". The focus is always visible.
- [ ] Esc closes the window without saving. Enter does nothing. Ctrl+S saves.
- [ ] Narrator (Windows + Ctrl + Enter) reads the label and the help text of each control.
- [ ] "Many fields (200)" opens without a long wait and scrolls smoothly.
- [ ] "Library too old" shows both versions. The link opens the releases page. Esc closes the window.

Then test the library in Streamer.bot itself. Copy the release build of `ExtensionConfigUi.dll` into the `dlls` folder
of Streamer.bot and restart Streamer.bot. Make a C# action that has only this DLL on the **References** tab and that
calls `ConfigUi.Show(definition, CPH)`. Start it with the **Test Trigger**.

- [ ] The action compiles without other references.
- [ ] The window opens in front of Streamer.bot. The main window is locked until the window closes.
- [ ] Save. The global variables `<name>` and `<name>_schema` are written, and the result is `Saved`.
- [ ] With `RequireLibrary` of a newer version, the message "Update needed" shows, nothing is read and the result is
      `LibraryTooOld`.
- [ ] Set the global variable `<name>` to a text of another extension. The conflict dialog shows. "Cancel" changes no
      variable, and the result is `Conflict`.
- [ ] Stop the action with "Abort" while the window is open. The main window of Streamer.bot is unlocked again.
- [ ] Each warning shows once in the log of Streamer.bot.

### Screenshots for the wiki

The screenshots in `docs/wiki/images` come from the examples in `ExtensionConfigUi.Examples`. After a change in the
window or in an example, make them again and commit the changed images:

```
dotnet build ExtensionConfigUi.Sandbox
ExtensionConfigUi.Sandbox/bin/Debug/net481/ExtensionConfigUi.Sandbox.exe --screenshots docs/wiki/images
```

Each method of a class `<Name>Examples` gives one image, in the folder of the wiki page of the class:
`IntegerExamples.MinOnly` becomes `Field-Types/Integer/min-only.png`, `ConfigWindowExamples.Pages` becomes
`Config-Window/pages.png`. The images are in English and in the dark theme, also on a system in another language. The
end of the method name changes the image:

| End of the name | Image                                                   |
| --------------- | ------------------------------------------------------- |
| `Opened`        | The first pop-up (list, drop-down or calendar) is open. |
| `Light`         | The light theme.                                        |
| `WithErrors`    | All fields are checked first, so their errors show.     |
| `Folder`        | The first page with pages below it is chosen.           |

The images of `ConfigWindowExamples` and `GroupsAndPagesExamples` show the whole window, all others only the fields. The
dialogs of `Saving-and-Conflicts` and the message of `Showing-the-Config-Window` come from `ScreenshotRunner` in the
sandbox. The window shows on the screen for a moment for each image. Do not move the mouse over it, because a control
under the mouse looks different.

The options `--culture` and `--theme` of the [sandbox](#sandbox) also change the screenshots. `--theme` sets the theme
of all images, also of the images with `Light` at the end of the name. The images in the wiki are made without these
options. To make images in another language or theme, write them to another folder:

```
ExtensionConfigUi.Sandbox/bin/Debug/net481/ExtensionConfigUi.Sandbox.exe --screenshots images-de --culture de-DE
```

## Code style

Formatting rules live in `.editorconfig` and are independent of any IDE:

- C# and XML-based files (`.csproj`, `.props`, `.slnx`, `.xaml`) are formatted by [CSharpier](https://csharpier.com).
- C# code style rules (naming, `var`, file-scoped namespaces, ...) are checked with `dotnet format`.
- Markdown, JSON and YAML are formatted by [Prettier](https://prettier.io). Markdown prose is wrapped at 120 columns.
- All text files are checked for line endings (LF), BOM, trailing whitespace and a final newline.

Requirements: the .NET 10 SDK, as pinned in `global.json` (CSharpier and the other .NET tools are installed from
`.config/dotnet-tools.json`) and Node.js (Prettier is installed from `package.json` on the first run).

To format everything, run this from a Bash shell (Git Bash on Windows):

```
scripts/format.sh
```

A Git pre-commit hook runs `scripts/format.sh --check --staged` and blocks commits with unformatted staged files. The
hook is activated automatically by the first `dotnet build` (it sets `core.hooksPath` to `.githooks`). In CI, a pull
request only checks the files it changes (`scripts/format.sh --check --since <ref>`), the pushes to `master` check all
files. A change to the formatter settings (`.editorconfig`, `.prettierrc.json`, `global.json`, `package.json`, the tool
list, ...) or to `scripts/format.sh` checks all files in the pull request too.

### Installing Node.js

Install the current LTS version:

- **Windows** (with [winget](https://learn.microsoft.com/windows/package-manager/winget/), included in Windows 11):

    ```
    winget install OpenJS.NodeJS.LTS
    ```

- **macOS and Linux** (with [Homebrew](https://brew.sh)):

    ```
    brew install node
    ```

Open a new terminal afterwards and verify the installation with `node --version`.

## Documentation (wiki)

The documentation is the project's GitHub wiki. Its source is `docs/wiki`, and a GitHub Actions workflow copies it to
the wiki on every merge to `master`. Never edit the wiki directly on GitHub, the next sync overwrites it. A pull request
that changes the public API or documented behavior updates the pages in the same pull request. The rules for writing
pages (English, file names, links, images and code examples taken from `ExtensionConfigUi.Examples`) are in
[`docs/wiki/README.md`](docs/wiki/README.md).

Check your changes locally (requires Node.js, see below) before you push:

```
node scripts/wiki/check.mjs
node --test scripts/wiki
```

The first command checks the pages (missing example files or regions, broken links and images, pages missing in the
sidebar), the second runs the tests of the checker. The same checks run in CI for every pull request that touches
`docs/wiki`, `ExtensionConfigUi.Examples` or `scripts/wiki`.

## Texts and translations

The texts that the library shows itself (buttons, messages, dialogs) are in `ExtensionConfigUi/Resources`. There is one
file for each language: `Strings.resx` is English (the reference language) and `Strings.de.resx` is German. All
languages are embedded in `ExtensionConfigUi.dll`. There are no extra files and no satellite DLLs.

**Add a new text:**

1. Add a constant to the class of its area in `ExtensionConfigUi/Text/Ui/Keys` (for example `ButtonKeys`). The key uses
   lowercase letters, digits and dots, for example `button.save`. Use an underscore between the words of one part, for
   example `error.number.not_whole`.
2. Add the text with the same key to `Strings.resx` and to `Strings.de.resx`. Use `{0}`, `{1}` for values. Every
   language must use the same placeholders.
3. Read the text with `UiLocalizer.Get(Key)`. Do not write texts in the code.

**Add a new language:**

1. Copy `Strings.resx` to `Strings.<culture>.resx` in the same folder. The culture is a language code such as `fr` or
   `pt-BR`.
2. Translate the values. Do not change the keys or the placeholders.
3. Open a pull request. The new file needs no other change.

A language can be incomplete. The library then shows the English text for each missing key. German must be complete. The
tests in `ExtensionConfigUi.Tests/Text/Ui/Resources` check the files: a valid culture name, the same placeholders as
English, no empty texts and no key that English does not have.

## Commit messages

Commits follow [Conventional Commits](https://conventionalcommits.org): `<type>[(scope)][!]: <description>`, for example
`feat(ui): add profile selector` or `fix: handle empty config`. The types are `feat`, `fix`, `perf`, `refactor`, `docs`,
`style`, `test`, `build`, `ci`, `chore` and `revert`. `feat` bumps the minor version, `fix` and `perf` the patch
version, and a `!` after the type (or a `BREAKING CHANGE:` footer) the major version. A Git `commit-msg` hook, activated
together with the pre-commit hook, rejects other messages. In pull requests, CI checks the title the same way, because
it becomes the commit message on squash merges.
