---
name: code-style
description: >-
    Format and name C# code the way this repo expects, so generated code commits cleanly with no reformat-only diff. Use
    this whenever you write or edit ANY code in this repo, for example new classes, methods, tests, refactors, or pasted
    snippets. Use it even if the user only asks for "the code" and never mentions formatting, style, or conventions. All
    code that you produce here must already match the project style. Treat this skill as on by default for code
    generation in this repo, not as an opt-in.
---

# Code style

The rules are in `.editorconfig`. The build enforces them as errors (`EnforceCodeStyleInBuild`, `AnalysisMode`
`Recommended`, `TreatWarningsAsErrors`). CSharpier formats the layout. `scripts/format.sh` runs all formatters. This
skill covers what a formatter does not fix.

## Usings and namespaces

- Put one `using` block at the top of the file. `System` namespaces come first, then the others, each in alphabetical
  order. Do not put blank lines between the groups (`dotnet_separate_import_directive_groups = false`).
- When you add a `using`, insert it at the correct alphabetical position. Do not re-sort the rest of the block.
- Use file-scoped namespaces (`namespace X;`).

## Naming

- Types, methods, properties, events and enums: `PascalCase`.
- Interfaces start with `I`.
- Private fields: `_camelCase`.
- Parameters and local variables: `camelCase`.
- **Avoid `Service`, `Manager` and `Impl` in class names.** A class name states what the class _does_. Use a descriptive
  name instead of a generic suffix.
- Test methods may use underscores (`Method_Scenario`). This is allowed only in `ExtensionConfigUi.Tests`.

## `var`

- Use `var` only when the type is clear from the right-hand side (for example `new List<string>()`).
- Write the type for built-in types (`int`, `string`, `bool`) and for all other cases where the type is not clear.

## Design

- **Only add an interface when more than one class implements it.** An interface with one implementation adds
  indirection and no benefit. Use the concrete class. Add the interface when the second implementation arrives. A type
  that is part of the public API for consumers to replace or mock is the exception.
- Reuse existing types and helpers before you add new ones.

## Layout

- 4 spaces, no tabs. Lines are 120 columns or less.
- Files use LF line endings, UTF-8 without BOM, no trailing whitespace, and one final newline.
- Leave CSharpier to decide how to wrap long parameter lists and call chains. Do not align code by hand.
- Run `scripts/format.sh` before you commit. The pre-commit hook blocks unformatted files.

## Self-check before finishing

Before you present generated or edited code, verify:

- [ ] `using` directives are sorted (`System` first) and in one block.
- [ ] File-scoped namespace.
- [ ] Names follow the rules above. No `Service`, `Manager` or `Impl` suffix.
- [ ] `var` only where the type is clear from the right-hand side.
- [ ] Interfaces only where 2 or more implementations exist (or where the public API needs one).
- [ ] You edited the existing file surgically. No whole-file rewrite, no diff changes on lines you did not mean to
      change.
- [ ] 4-space indentation, no tabs, nothing over 120 columns.
- [ ] No stacked blank lines (one at most). The file ends with a single newline. No trailing whitespace.
- [ ] The code builds without warnings (`dotnet build`). Analyzer warnings are errors.
- [ ] The result looks like the rest of the file you touched.

If something does not fit these rules cleanly, copy the style of the surrounding file and mention the problem. Do not
invent a new pattern.
