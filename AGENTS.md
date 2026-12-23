# Agent Guidelines

## Answer questions, don't act on them

When the user asks a question, answer the question. Do not make an independent decision or start implementing a solution
on your own.

- If the user asks for a recommendation, an explanation or a comparison, give that answer and stop.
- Only make changes after the user has explicitly confirmed what should be done.
- If a message contains both a question and an instruction, answer the question first and wait for confirmation before
  acting on anything that depends on the answer.

## Ask multiple questions one at a time

When there is more than one question for the user, do not list them all in a single message. Ask them one at a time and
interactively (for example with the `AskUserQuestion` tool), and wait for each answer before asking the next one.

- Later questions may depend on earlier answers, so adapt the next question to the answer you received.
- Offer concrete options with a recommendation where that is possible.

## Keep the graphify graph up to date

The knowledge graph in `graphify-out/` (ignored by Git) is rebuilt by the graphify git hooks in `.githooks` after every
commit. The hooks only pick up code changes, so Markdown changes are missing from the graph.

- After committing a change to Markdown files, run `/graphify --update` so the new Markdown is added to the graph.

## Communication style

- Use the `/ste` skill for all prose that you write. Apply it every time, not only when I ask.
    - This applies to chat replies, explanations, summaries, commit and PR text, and code comments.
    - It does not apply to code, log output, quoted external text (for example pasted Jira text or error messages), or
      structured skill outputs (such as Superpowers plans, review checklists, and status tables).

## Skill workflow

- Keep Ponytail in `lite` mode by default (`/ponytail lite`) to prevent unnecessary abstractions. Use `/ponytail-review`
  before opening a pull request.
- Use Superpowers for multi-step features and TDD execution, but always stop for user confirmation after presenting a
  plan.
- Prefer JetBrains Rider MCP tools over `graphify-out/` for C# symbol resolution, usages, and type hierarchies. Use
  `graphify-out/` for cross-cutting architecture and documentation context.

## Architecture & Stack

- **Product:** one library DLL (`ExtensionConfigUi`, `net481`, SDK pinned in `global.json`). Inline actions of
  Streamer.bot reference it and pass their `CPH` object (`IInlineInvokeProxy`).
- **UI:** WPF with MVVM. Use the existing `ObservableObject` and `RelayCommand` in `ViewModels/Support`. Do not add an
  MVVM package.
- **Dependencies:** reference only assemblies that Streamer.bot ships. Do not add a NuGet package that the DLL needs at
  run time.
- **Tests:** NUnit (`[TestFixture]`, `[Test]`, `Assert.That(...)`).

### Boundaries

- Keep `.xaml.cs` code-behind files limited to view code (`InitializeComponent()`, view events, dependency properties of
  controls). Do not put business logic in code-behind.
- Types in the `Ui` namespace do not use the storage, the variables or the values (`UiBoundaryTests` checks this).
- Only the public entry points (such as `ConfigReader` and `ConfigUi`) accept `IInlineInvokeProxy`. Internal code uses a
  narrow interface, for example `IVariableStore` (implemented by `CphVariableStore`). Extend it or add a new one for
  other `CPH` calls.

## Code rules

The build and `scripts/format.sh` enforce C# formatting via CSharpier, code style via `dotnet format`, and
Markdown/JSON/YAML formatting via Prettier (120-column wrap, see `.editorconfig` and `.prettierrc.json`). Run
`scripts/format.sh` and `dotnet build` instead of checking these rules by hand. Five rules are not enforced:

- Do not use `Service`, `Manager` or `Impl` in a class name. A class name states what the class does.
- Add an interface only when more than one class implements it (a test fake counts), or when consumers replace or mock a
  public type.
- Reuse existing types and helpers before you add new ones. Check the codebase with `search_symbol` first, and prefer
  built-in .NET or Streamer.bot APIs over custom wrappers.
- Do not block the WPF UI thread with `.Result` or `.Wait()`. Use `async` and `await`.
- Edit an existing file in small steps. Do not rewrite a whole file and do not change lines that you did not mean to
  change.

## Testing & Verification

- Follow TDD for new logic and ViewModel behavior: write a failing NUnit test first, then make it pass.
- Maintain at least 90% total line and branch coverage (`ExtensionConfigUi.Tests.csproj` fails the build below 90%).
  Cover edge cases and error branches, and verify with `dotnet test -p:CollectCoverage=true` when adding branches.
- The build treats code analysis warnings as errors. Fix all compiler and analyzer warnings before finishing.
- If you change public APIs or documented behavior, update `docs/wiki` and `ExtensionConfigUi.Examples` in the same
  change and run `node scripts/wiki/check.mjs` and `node --test scripts/wiki`.
- After you edit code, run `get_file_problems`, `scripts/format.sh`, `dotnet build`, and the affected tests
  (`dotnet test --filter "FullyQualifiedName~<class or namespace>"`). Affected tests are the tests of the changed types
  and of their users (`find_usages`).
- Run all tests (`dotnet test`) once before you commit or push.
- Do not mark a task as done until the build succeeds and all NUnit tests pass.

## Refactoring

- Use the JetBrains (Rider) MCP tools for each refactoring, for example to rename a symbol or to move a type to another
  namespace. They update all references. Do not change the references by hand or with text replacement.
- Use these tools for other refactorings: `safe_delete` to remove a symbol, `change_api_signature` to change a method
  signature, and `extract_method`, `extract_interface` and `extract_base_class` to extract code.

## Code analysis

- Use the JetBrains (Rider) MCP tools to find code. They know the types of the solution, so they are more exact than a
  text search.
    - `find_usages` and `find_implementations` show where a symbol is used or implemented. Use them before you change or
      delete a public member.
    - `get_symbol_info` and `get_class_hierarchy` explain a symbol and its base types.
    - `search_symbol` finds a type or member by name. Use it to reuse existing types and helpers.
- Use `get_file_problems` after you edit a file. It shows compiler errors and inspection warnings without a full build.
