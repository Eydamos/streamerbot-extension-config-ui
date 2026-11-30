---
name: docs-sync
description: >-
    Check whether a code, config or workflow change has invalidated a Markdown file (README.md, CONTRIBUTING.md,
      AGENTS.md) or a wiki page under docs/wiki, and update the affected files in the same PR. Use after implementing a
      change and before opening a pull request, whenever the change touched the public API, the UI, GitHub workflows,
      build steps, tooling or the behaviour of a documented feature. Also use when the user asks whether the docs are
      still accurate, to sync docs with code, or to check for doc drift.
---

# Keep the Markdown Files and the Wiki in Sync With the Code

Docs in this repo are load-bearing: engineers **and agents** answer questions from them instead of reading the source. A
stale doc doesn't fail a build or a test — it silently produces wrong answers.

Two groups of files are in scope:

- **Markdown files in the repository** (`README.md`, `CONTRIBUTING.md`, `AGENTS.md`, and others). They describe build
  steps, requirements, tooling, workflows, conventions, project structure and features.
- **Wiki pages** in `docs/wiki`. A CI job syncs them to the GitHub wiki on every merge to `master`.

`CHANGELOG.md` is out of scope. Release-please generates it from the commit messages. Do not edit it by hand.

This skill is a **gate before opening a PR**, not a research task. Most runs end in "nothing to update" and take under a
minute.

## When to run

- Before `gh pr create`.
- When the user asks "are the docs still right?", "update the docs", or reports doc drift.

Skip it for pure test changes, pure refactors with no behaviour change, and changes confined to a module whose docs you
already updated.

## Step 1 — List what the change actually touched

```bash
git diff --name-only master...HEAD
```

Work from this list, not from memory. The point is to catch the file you changed and _forgot_ was documented.

Ask for each changed file:

- Does it change the public API or a behavior that a wiki page describes?
- Does it change the UI? Then the screenshots in `docs/wiki/images` can be out of date.
- Does it change build steps, requirements, tooling, workflows, conventions or the project structure? Then `README.md`,
  `CONTRIBUTING.md` and `AGENTS.md` can be out of date.

## Step 2 — Grep on the old value

For values like a class name, a workflow filename, an enum value, etc. — grep all Markdown files for the **old** value:

```bash
git grep -n '<old-value>' -- '*.md'
```

Search hyphenated, spaced, and camelCase variants of a renamed feature (`on-delete`, `on delete`, `onDelete`,
`OnDelete`); prose often spells a name differently than the code does.

## Step 3 — Fix, don't just flag

Update the doc in the **same PR** as the code change.

Rules when editing:

- **Verify before writing.** Every claim must be traceable to a file in this repo or a live read-only check. Never copy
  a number forward because it was already in the doc.
- If you can't verify a claim, say so explicitly in the doc rather than leaving it as an unqualified assertion.
- Write all prose with the `/ste` skill. This applies to wiki pages and other Markdown text. It does not apply to code,
  log output or quoted external text.
- Use correct heading hierarchy, code fences with language tags, and keep the space padding of existing tables.

### Extra rules for wiki pages (`docs/wiki`)

- Write the wiki in English.
- Edit the pages in `docs/wiki` only. **Never** edit the GitHub wiki directly. The sync job overwrites it.
- Follow the page rules (file names, links, code examples from `ExtensionConfigUi.Examples`) in
  [`docs/wiki/README.md`](../../../docs/wiki/README.md).
- Put screenshots in `docs/wiki/images`. Update them in the same change when the UI changes.
- Mark a feature that was added after the first release with a "Since X.Y.Z" note. Add "(unreleased)" until the release
  with that version is published.
- Run the page check and fix all errors:

    ```bash
    node scripts/wiki/check.mjs
    ```

## Step 4 — Deleting or renaming a doc

Deletion has a trailing edge that is easy to miss:

- Remove the doc's images too.
- Remove it from [`docs/wiki/_Sidebar.md`](../../../docs/wiki/_Sidebar.md) or the relevant index.
- Fix inbound links: `git grep -n '<old-doc-name>.md' -- '*.md' '*.yaml'`.

To find orphaned assets after removing a doc:

```bash
repo_root=$(git rev-parse --show-toplevel)
cd "$repo_root" || exit 1
referenced_file=$(mktemp)
trap 'rm -f "$referenced_file"' EXIT

# Scan every Markdown file in the repo, not just docs/ — root docs (README.md, CONTRIBUTING.md,
# AGENTS.md). One pass builds the full set of
# resolved image targets up front, avoiding a re-scan of every doc for every asset. Each file is
# flattened to one line first so alt text that wraps across lines still matches. Angle-bracket
# destinations (`![alt](<path with spaces.png>)`) are unwrapped before resolving.
while IFS= read -r -d '' document; do
  document_directory=$(dirname "$document")
  while IFS= read -r target; do
    target="${target#<}"
    target="${target%>}"
    realpath "$document_directory/$target" 2>/dev/null
  done < <(tr '\n' ' ' < "$document" | grep -oE '!\[[^]]*\]\(<[^>]*>|!\[[^]]*\]\([^ )]+' | sed -E 's/.*\]\(//')
done < <(git ls-files -z -- '*.md') | sort -u > "$referenced_file"

git ls-files -z -- 'docs/**/*.png' 'docs/**/*.jpg' 'docs/**/*.jpeg' 'docs/**/*.gif' 'docs/**/*.svg' 'docs/**/*.webp' |
  while IFS= read -r -d '' asset; do
    grep -qxF "$repo_root/$asset" "$referenced_file" || echo "ORPHAN $asset"
  done
```

## Step 5 — Report

State plainly which docs you checked and what you changed. If nothing needed updating, say "docs checked, no drift" and
name the docs you checked — that tells the reviewer the gate ran.
