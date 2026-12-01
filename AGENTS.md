# Agent Guidelines

## Answer questions, don't act on them

When the user asks a question, answer the question. Do not make an independent decision or start implementing a solution
on your own.

- If the user asks for a recommendation, an explanation or a comparison, give that answer and stop.
- Only make changes after the user has explicitly confirmed what should be done.
- If a message contains both a question and an instruction, answer the question first and wait for confirmation before
  acting on anything that depends on the answer.

## Ask multiple questions one at a time

When there is more than one question for the user, do not list them all in a single message. Ask them one by one and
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
    - It does not apply to code, log output, or quoted external text (for example pasted Jira text or error messages).

## Code rules

The build and `scripts/format.sh` enforce naming, `var`, namespaces, usings and layout (see `.editorconfig`). Run
`scripts/format.sh` and `dotnet build` instead of checking these rules by hand. Four rules are not enforced:

- Do not use `Service`, `Manager` or `Impl` in a class name. A class name states what the class does.
- Add an interface only when more than one class implements it. A public type that consumers replace or mock is the
  exception.
- Reuse existing types and helpers before you add new ones.
- Edit an existing file in small steps. Do not rewrite a whole file and do not change lines that you did not mean to
  change.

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
