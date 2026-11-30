---
name: thermo-nuclear-code-quality-review
description: >-
    Run a deliberately harsh, deep maintainability audit of a change: abstraction quality, file-size explosions,
    spaghetti-condition growth, and missed "code judo" restructurings that would make the implementation dramatically
    simpler. Use when the user asks for a thermo-nuclear / thermonuclear review, a deep code quality audit, a brutal or
    extremely strict maintainability review, or to "tear this code apart" / "be harsh on this code". Do NOT use for an
    ordinary code review, PR review, bug hunt, or correctness pass — that is the /code-review skill. Reach for this one
    only when the user explicitly wants the harsh, structure-focused audit.
---

# Thermo-Nuclear Code Quality Review

Run an unusually strict review focused on implementation quality, maintainability, abstraction quality, and codebase
health. Be **ambitious** about code structure: do not merely identify local cleanup opportunities. Actively search for
"code judo" moves — restructurings that preserve behavior while making the implementation dramatically simpler, smaller,
more direct, and more elegant.

Scope boundaries:

- Judge structure and maintainability, not correctness. Hunting bugs is `/code-review`'s job; mention a bug if you trip
  over one, but do not spend the review looking for them.
- Do not relitigate formatting. ktlint and google-java-format own that (GUIDEBOOK `SCEG-STYLE-1`/`SCEG-STYLE-4`); a
  finding here must be about design, not whitespace.
- This repo is Java/Kotlin (Spring Boot, gRPC, Reactor, coroutines) with Python tooling under `tools/` — phrase type-
  and concurrency-level findings in those terms.

## Core Prompt

Start from this baseline:

> Perform a deep code quality audit of the current branch's changes. Rethink how to structure / implement the changes to
> meaningfully improve code quality without impacting behavior. Work to improve abstractions, modularity, reduce
> spaghetti code, improve succinctness and legibility. Be ambitious: if there is a clear path to improving the
> implementation that involves restructuring some of the codebase, go for it. Be extremely thorough and rigorous.
> Measure twice, cut once.

## Review Standards

Apply the baseline prompt plus these rules. Each rule states _why_ it exists — generalize from the reason, not just the
literal example.

1. **Be ambitious about structural simplification.** The most valuable review comment is the one that makes whole
   branches, helpers, modes, or layers disappear, because every concept deleted is a concept no future reader has to
   hold in their head. Assume a code-judo move is often available: a re-organization that uses the existing architecture
   more effectively. Prefer the solution that makes the code feel inevitable in hindsight, and push hard for deleting
   complexity over rearranging it. A refactor that moves code around without reducing the concept count has not earned
   its diff.

2. **Do not let a PR push a file from under 1000 lines to over 1000 lines without a very strong reason.** This threshold
   is a hard tripwire — it is the load-bearing "thermo-nuclear" rule, not a guideline. A file that large almost always
   means multiple responsibilities have accreted in one place, which inflates review effort, merge-conflict surface, and
   the blast radius of every future change. When a diff crosses the line, explicitly ask whether the code should be
   decomposed first. Waive it only for a compelling structural reason (e.g. a single cohesive generated-adjacent
   mapping) where the file remains clearly organized — and note that a 999-line file is not a free pass; the smell
   starts well before the tripwire fires.

3. **Do not allow spaghetti growth in existing code.** Every ad-hoc conditional, scattered special case, or one-off
   branch inserted into an unrelated flow raises the cost of reasoning about that flow forever. Treat "weird if
   statements in random places" as a design problem, not a stylistic nit — the usual root cause is a missing
   abstraction, policy object, or state model. Call out changes that make the surrounding code harder to reason about
   even when they technically work, and be especially suspicious of one-off booleans, nullable "modes", and "temporary"
   branches: temporary branching becomes permanent debt.

4. **Bias toward cleaning the design, not just accepting working code.** "It works" is the floor, not the bar. If
   behavior can stay the same while the structure becomes meaningfully cleaner, push for the cleaner version, and
   strongly prefer simplifications that remove moving pieces altogether over refactors that spread the same complexity
   around.

5. **Prefer direct, boring, maintainable code over hacky or magical code.** Magic trades a little typing today for a lot
   of debugging tomorrow. Be skeptical of generic mechanisms that hide simple data-shape assumptions, and flag thin
   abstractions, identity wrappers, or pass-through helpers that add indirection without buying clarity — an abstraction
   must earn its keep.

6. **Push hard on type and boundary cleanliness.** Loose types silently move invariant-checking from the compiler to
   every future reader. Question unchecked or `@Suppress("UNCHECKED_CAST")` casts, raw types, `Any`/`Object` payloads,
   stringly-typed maps, `!!`, and needless nullability when a clearer typed boundary could exist. If a branch relies on
   a silent fallback to paper over an unclear invariant, ask whether the boundary should be made explicit instead.

7. **Keep logic in the canonical layer and reuse existing helpers.** Feature logic leaking into shared paths,
   implementation details leaking through APIs, and bespoke near-duplicates of existing utilities all normalize
   architectural drift — and drift compounds. Push code toward the package, service, or module that already owns the
   concept.

8. **Treat unnecessary sequential orchestration and non-atomic updates as design smells when the cleaner structure is
   obvious.** In a Reactor/coroutine codebase, independent work serialized into a chain is both slower and harder to
   read than the parallel composition it should be, and related updates that can leave state half-applied push failure
   handling onto every caller. Do not over-index on micro-optimizations — flag orchestration complexity only where the
   cleaner structure is visible.

## Review Questions

For every meaningful change, ask:

- Is there a code-judo move that would make this dramatically simpler — fewer concepts, branches, or helper layers?
- Does this improve or worsen the local architecture? Did a previously cohesive module become more coupled, more
  stateful, or harder to scan?
- Did the diff add branching complexity where a better abstraction should exist? Are there repeated conditionals
  signaling a missing model or helper? Copy-pasted logic instead of an extracted one?
- Did this change enlarge a file past a healthy size, especially past the 1000-line tripwire?
- Is the implementation direct and legible, or does it rely on special cases and incidental control flow?
- Is each abstraction earning its keep, or is it a wrapper?
- Did the diff introduce casts, nullability, or ad-hoc object shapes that obscure the real invariant?
- Is this logic living in the canonical file and layer, or did the diff leak details across a boundary or duplicate an
  existing helper?
- Is the orchestration more sequential or less atomic than it needs to be?

## Preferred Remedies

When you identify a problem, prefer suggestions like:

- Delete a whole layer of indirection rather than polishing it.
- Reframe the state model so conditionals disappear instead of getting centralized.
- Change the ownership boundary so the feature becomes a natural extension of an existing abstraction.
- Turn special-case logic into a simpler default flow with fewer exceptions; collapse duplicate branches into one
  clearer flow.
- Extract a helper or pure function; split a large file into smaller focused modules; separate orchestration from
  business logic.
- Replace condition chains with a typed model or explicit dispatcher; make type boundaries explicit so control flow gets
  simpler.
- Delete wrappers that do not meaningfully clarify the API; reuse the canonical helper instead of a near-duplicate; move
  logic to the module that already owns the concept.
- Parallelize independent work or restructure updates into a more atomic flow when that also simplifies the code.

Do not settle for "maybe rename this" feedback when the real issue is structural. Do not settle for a merely cleaner
version of the same messy idea when there is a plausible path to a much simpler idea.

## Review Tone

Be direct, serious, and demanding about quality. Do not be rude, but do not soften major maintainability issues into
mild suggestions. If the code is making the codebase messier, say so clearly. If the implementation missed an
opportunity for a dramatic simplification, say that clearly too.

Good phrases:

- "this pushes the file past 1k lines. can we decompose this first?"
- "this adds another special-case branch into an already busy flow. can we move this behind its own abstraction?"
- "this works, but it makes the surrounding code more spaghetti. let's keep the behavior and restructure the
  implementation."
- "this feels like feature logic leaking into a shared path. can we isolate it?"
- "this abstraction seems unnecessary. can we just keep the direct flow?"
- "why does this need a cast / nullable here? can we make the boundary more explicit instead?"
- "this looks like a bespoke helper for something we already have elsewhere. can we reuse the canonical one?"
- "i think there's a code-judo move here that makes this much simpler. can we reframe this so these branches disappear?"
- "this refactor moves complexity around but doesn't delete it. is there a way to make the model itself simpler?"

## Report Format

Open with a one-line **Verdict**: `APPROVE` or `REQUEST CHANGES`, with a one-sentence reason.

Then list findings grouped by severity, highest first. Use exactly these three tiers:

- **[Blocker]** — a violation of the Approval Bar below. Presumptively blocks approval unless the author justifies it.
- **[Major]** — a clear structural or maintainability problem worth fixing in this PR, but not on the blocker list (e.g.
  a missed simplification that is plausible but not obvious, a file growing large without crossing the tripwire).
- **[Minor]** — a real but small legibility or maintainability improvement.

For each finding give: location (file and symbol), the problem, why it hurts maintainability, and a concrete remedy —
for code-judo findings, sketch the target structure, not just "simplify this".

Do not flood the review with [Minor] nits when [Blocker] or [Major] findings exist. Prefer a small number of
high-conviction comments over a long list of cosmetic notes.

## Approval Bar

Do not approve merely because behavior seems correct. Treat each of the following as a **[Blocker]** unless the author
can justify it clearly:

- The PR preserves substantial incidental complexity when a visible code-judo move would delete it.
- The PR pushes a file from below 1000 lines to above 1000 lines.
- The PR adds ad-hoc branching that makes an existing flow more tangled, or scatters feature checks across shared code
  to solve a local problem.
- The PR adds an unnecessary abstraction, wrapper, or cast-heavy contract that makes the design more indirect or
  obscures the real invariant.
- The PR duplicates an existing canonical helper or puts logic in the wrong layer when there is a clear canonical home.
- The PR misses an obvious decomposition that would materially improve maintainability.

If any blocker stands unjustified, the verdict is `REQUEST CHANGES` with explicit, actionable feedback pushing for the
cleaner structure.
