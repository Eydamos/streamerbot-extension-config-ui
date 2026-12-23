---
name: dev-workflow
description: >-
    End-to-end development workflow for a single task in this repo. Takes a GitHub issue number or URL, or a task that
    the developer describes, gathers the requirement, drives an iterative plan with the developer, implements the change
    following the repo conventions, reviews it until the review has nothing left to report, and prepares one PR
    (stopping for confirmation before pushing). Use when the user says "work on #123", pastes an issue URL, or asks to
    develop or implement a task end-to-end.
---

# Development workflow skill

Drive one task from requirement to a ready-to-push PR. Run the stages below in order. Do not skip ahead. Each stage
feeds the next, and the developer stays in the loop at the plan and PR gates. The plan document under `.claude/plan/` is
the handoff between the stages. It is a local working file. It is gitignored, so never stage or commit it.

This repo is `Eydamos/streamerbot-extension-config-ui` (default branch `master`, `gh` CLI available). Read this skill
together with the repo rules in [`../../../AGENTS.md`](../../../AGENTS.md) and
[`../../../CONTRIBUTING.md`](../../../CONTRIBUTING.md).

## Guardrails (read first)

- **The requirement comes from the developer or from a GitHub issue.** If the requirement is unclear or the issue can't
  be read, stop and ask the developer. Do not guess the requirement.
- **Never create a branch, commit, push, or open a PR without explicit developer confirmation.** Implement locally, then
  ask.
- **Reuse existing code, patterns, and dependencies.** Do not add a new NuGet or npm package when the repo already has a
  way to do the same thing.
- **Follow the answer-first rule in AGENTS.md.** Answer a question before you act. Ask more than one question one at a
  time.
- **Avoid context blow-up.** If you already know some information, do not gather it again.
- **Two loops run until they come back empty.** The plan goes through `grill-me` rounds until a round raises no new
  point and no question is open (Stage 2). The change goes through `thermo-nuclear-code-quality-review` rounds until a
  round reports nothing to change (Stage 3). Do not stop a loop early, and do not call a loop done while a finding or a
  question is open.
- **Everything goes into one PR.** The fixes that come from the reviews are part of the same PR as the task. Do not open
  a follow-up PR for them.
- **Avoid duplicate work.** Before planning, check for an open PR or branch that already implements the task. If one
  exists, tell the developer and confirm the direction before you continue.

## Stage 0 — Input and setup

- The skill argument is an issue number (for example `#123`), an issue URL, or a description of the task. If none was
  given, ask for it. Reduce a URL to the issue number.
- Check the state of the working tree with `git status`. Note the current branch.

## Stage 1 — Gather context

Goal: understand the requirement well enough to plan.

- **Issue (if there is one).** Read it with `gh issue view <number> --comments`. Read the description, the acceptance
  criteria, the comments, and the linked issues and PRs.
- **Existing plans.** Look in `.claude/plan/` (for example `Main-plan.md`) and in `TODO.md` for a plan that covers the
  task. Follow it, unless the developer says otherwise.
- **GitHub history.** Search earlier PRs, issues and commits for the same area (`gh pr list --search`,
  `gh issue list --search`, `git log`). Check for an open PR or branch for this task.
- **Codebase.** Find the relevant projects, files and patterns to reuse. The projects are `ExtensionConfigUi`,
  `ExtensionConfigUi.Examples` and `ExtensionConfigUi.Tests`. If `graphify-out/` exists, use the `graphify` skill first.

**Then post a context summary** to the developer. Say what the task needs and what each source gave you. Say which
sources you skipped or could not use, and why. This shows missing context before the planning starts.

## Stage 2 — Plan (iterative, grilled until nothing is open)

- Write the plan to `.claude/plan/<short-name>.md`. Put in it: the goal, the files and types to change (with the folder
  of each type: look at the existing folders first, the namespace follows the folder, and a folder holds one kind of
  type), the tests to add, the docs to update, and open questions. Set its `Status` to `Draft`.
- Apply the repo rules while you plan: `AGENTS.md`, `CONTRIBUTING.md`, and the wiki rules in
  [`docs/wiki/README.md`](../../../docs/wiki/README.md) for a change to the public API or to documented behavior.
- **Grill the plan until nothing comes back.** As soon as the plan is written, run the `grill-me` skill on it. One round
  is one pass over the plan:
    1. List every open point: each open question in the plan, each decision that has more than one sensible option, each
       place where the plan and the code disagree, and each place where two parts of the plan disagree. Look into the
       code first, and ask the developer only what the code cannot answer.
    2. Ask the questions one at a time, with a recommendation each. Wait for each answer before the next question.
    3. Write every answer into the plan. Change the parts of the plan that the answer changes.
    4. Read the changed plan again. Does the answer raise a new point or make a new question? Then start the next round.
       Stop only when a full round finds **no new point and no open question**. Say so to the developer in one line. If
       the same point comes back in three rounds in a row, stop the loop and ask the developer how to decide it.
- Set `Status` to `Approved` only after the grill loop has ended and the developer approves the plan.

## Stage 3 — Implement

- Only continue when the plan's `Status` is `Approved`.
- Make the changes as the plan says. Follow the code rules in `AGENTS.md` and the formatting rules in `CONTRIBUTING.md`.
  Reuse existing patterns.
- Write tests with NUnit in `ExtensionConfigUi.Tests`. Mirror the folder of the code under test. CI fails the build when
  the line or branch coverage is below 90%.
- Build and test with `dotnet build` and `dotnet test`. The build treats code analysis warnings as errors.
- Format your changes with `scripts/format.sh` from a Bash shell. The pre-commit hook blocks unformatted files.
- Run the `docs-sync` skill. A change to the public API or to documented behavior updates `README.md` or `docs/wiki` in
  the same PR. Run `node scripts/wiki/check.mjs` and `node --test scripts/wiki` when you touch the wiki, the examples or
  `scripts/wiki`.
- Run `code-review` and `simplify` on the diff before you propose the PR. Run `security-review` for a security-sensitive
  change.
- **Review the change until nothing comes back.** Before you prepare the PR, run the
  `thermo-nuclear-code-quality-review` skill on the diff of the branch. One round is one review plus its fixes:
    1. Run the review on the whole diff against `master` (or against the base branch of a stack).
    2. If the verdict is `REQUEST CHANGES` or the report has a finding that is worth fixing, make the changes. Reuse the
       existing code and keep the behavior. Then run `dotnet build`, `dotnet test` and `scripts/format.sh`.
    3. Run the review again on the new diff. Stop only when a round reports **nothing to change** (verdict `APPROVE` and
       no finding left that you would fix). A finding that you reject on purpose needs a reason. Write the reason in the
       PR text. If the same finding comes back in three rounds in a row, stop and ask the developer.
- The changes from the review rounds stay in the same branch and the same PR. Do not start a second PR for them.

## Stage 4 — Prepare PR (STOP before pushing)

- Check that the review loop of Stage 3 ended with a round that had nothing to change. If not, go back to Stage 3.
- Summarize the diff, the test results, the rounds of the review (how many, what changed), and the proposed branch,
  commit and PR text. **Then stop and ask for explicit confirmation before any push.**
- Write all commit and PR text with the `ste` skill.
- On confirmation, run the `git-workflow` skill ([git-workflow](../git-workflow/SKILL.md)). It owns branch, commit, push
  and PR creation. It uses Conventional Commits and the PR template. Link the issue in the PR (for example
  `Closes #123`) when there is one. The changes from the review rounds go into the same PR. Commit them as logical
  commits of this PR, or fold them into the commit they belong to.
- Do not edit `CHANGELOG.md`. release-please generates it.
- Do **not** merge the PR.

## References

- Repo rules: [AGENTS.md](../../../AGENTS.md), [CONTRIBUTING.md](../../../CONTRIBUTING.md)
- Wiki rules: [`docs/wiki/README.md`](../../../docs/wiki/README.md)
- PR template: [`../../../.github/PULL_REQUEST_TEMPLATE.md`](../../../.github/PULL_REQUEST_TEMPLATE.md)
- Related skills: [docs-sync](../docs-sync/SKILL.md), [git-workflow](../git-workflow/SKILL.md), [ste](../ste/SKILL.md),
  `grill-me`, `thermo-nuclear-code-quality-review`, `code-review`, `simplify`, `security-review`
