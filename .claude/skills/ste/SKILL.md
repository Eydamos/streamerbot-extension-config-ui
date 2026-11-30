---
name: ste
description:
    "Rewrites technical English into plain, unambiguous text inspired by ASD-STE100 Simplified Technical English (STE,
    STE100). Use for documentation, READMEs, runbooks, code comments, commit and PR text, error messages, tool
    descriptions and prompts when asked to apply STE or STE100, write in Simplified Technical English, simplify,
    disambiguate, or make text easier to parse. Not for creative or marketing copy."
---

# Simplified Technical English (STE)

This skill rewrites technical English into plain, unambiguous text inspired by ASD-STE100 Simplified Technical English.
It borrows the standard's sentence discipline without aiming for full STE compliance: no dictionary check, no hard caps,
no compliance claim.

## When to Use This Skill

- Documentation, READMEs, runbooks, or code comments read as dense, jargon-heavy, or ambiguous.
- Commit text, PR descriptions, changelogs, or explanatory prose need a plainer rewrite.
- Error messages, tool descriptions, prompts, or inter-agent instructions must be easy to parse without a human to
  resolve ambiguity.
- A reader asked for an STE, STE100, plain-language, or disambiguated rewrite.

This skill is not for creative or marketing copy — the result is deliberately flat and literal. Do not apply it where
voice, nuance, or persuasion is the point.

## Approach

There is one approach: apply the structural rules below and treat the lexical rules as preferences. Sentence length
targets are about 20 words for instructions and procedures and about 25 words for descriptions. Shorter is not
automatically better. Stop when the sentence is unambiguous.

## Core Rewrite Rules

### Structural rules — apply these

| Rule                         | Do                                                                                      | Don't                                                                                                                                                                                                                              |
| ---------------------------- | --------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Active voice                 | "The agent deletes the file."                                                           | "The file is deleted (by the agent)." — unless the actor is genuinely unknown or irrelevant                                                                                                                                        |
| No phrasal verbs (Rule 9.3)  | "Remove the panel." / "Start the job."                                                  | "Take off the panel." / "Spin up the job." — a two-word verb has meanings the parts do not predict                                                                                                                                 |
| One instruction per sentence | "Open the file. Read line 3."                                                           | "Open the file and read line 3, then check if it matches."                                                                                                                                                                         |
| Sentence length              | Aim for about 20 words for instructions and procedures, about 25 words for descriptions | Long compound or subordinate-clause sentences                                                                                                                                                                                      |
| No semicolons (Rule 8.1)     | Split into separate sentences                                                           | Any semicolon at all — STE bans the mark outright, not only as a clause join. (Rule 8.1 permits every other standard punctuation mark. The em dash is not banned by STE, though it often signals a sentence that should be split.) |
| Noun clusters                | 3 or fewer words stacked as a noun phrase ("fuel pump valve")                           | 4 or more word noun stacks ("high pressure fuel pump inlet valve assembly")                                                                                                                                                        |
| No ellipsis                  | Keep the subject, verb, and article explicit even if it reads longer                    | Drop words to save space ("Files not backed up will be lost" reads as ambiguous about which files)                                                                                                                                 |
| Keep modality                | "The request **may have** failed." stays "may have"                                     | Promote a hedge to a fact ("The request failed.") or invent a certainty the source did not state                                                                                                                                   |
| Paragraph limits             | One topic per paragraph, 6 or fewer sentences                                           | Multi-topic paragraphs                                                                                                                                                                                                             |
| Lists for sequences          | Use a numbered or bulleted list for 3 or more steps or conditions                       | Bury a sequence inside one prose sentence                                                                                                                                                                                          |

### Lexical rules — preferences, not checks

| Rule                        | Do                                                                                                                                                       | Don't                                                                                                     |
| --------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------- |
| One word, one meaning       | Pick one verb for one action and reuse it every time (for example always "check", never mix "check", "verify" and "confirm" for the same action)         | Rotate synonyms for the same idea across a document                                                       |
| One part of speech per word | "Apply oil to the valve" (oil as noun)                                                                                                                   | "Oil the valve" (oil as verb) — prefer the noun form when both read equally well                          |
| Verb, not noun (Rule 3.7)   | "Analyze the log."                                                                                                                                       | "Perform an analysis of the log." — a noun form of an action makes the sentence longer and hides who acts |
| Domain terms                | Keep necessary technical nouns and verbs, but define them once if not common English (STE allows a project-specific glossary beyond its base dictionary) | Use jargon without ever defining it                                                                       |

### Simple tenses — apply with one exception

STE permits infinitive, imperative, simple present, simple past, simple future, and past participle as adjective. It
excludes present perfect and other compound forms: "we received the report", not "we have received the report".

Where the compound form carries information the simple form cannot — current relevance, or a hedge as in "may have
failed" — keep it. Elsewhere, follow the rule.

## Scan Checklist

These six habits cover most of what makes machine-written English hard to parse. Each one is mechanical: you can point
at the exact word or punctuation mark that breaks the rule, with no judgment call. Scan for all six before you rewrite
anything.

1. **Synonym rotation** — the same thing gets several names in one document ("the user", "the customer", "the client").
   The reader cannot tell whether they are one thing or three. Fix: pick one name, use it every time.
2. **Hedge stacking** — helper verbs and qualifiers pile up until the sentence asserts nothing ("it is important to note
   that this may potentially help to improve"). Fix: state the claim, or delete it.
3. **Nominalization** — an action frozen into a noun ("perform an analysis of", "provides assistance to"). Fix: use the
   verb ("analyze", "helps").
4. **Marketing adjectives** — words that claim quality instead of showing it: seamless, robust, powerful, cutting-edge,
   effortless, blazing-fast. Fix: delete, or replace with the measurement that earns the claim.
5. **Run-on sentences** — several ideas joined by semicolons or em dashes. Fix: one idea per sentence.
6. **Soft phrasal verbs** — spin up, reach out, dive into, kick off. Fix: use the single plain verb (start, contact,
   read, begin).

## Process

1. Read the input text once for meaning — do not start rewriting before you understand what it must still say afterward.
2. Walk it sentence by sentence against the Core Rewrite Rules tables and the Scan Checklist.
3. Rewrite each flagged sentence to fix the violation while preserving the original meaning exactly. If a rewrite would
   drop necessary precision (a safety condition, a scope qualifier, a number), keep the longer phrasing. Where a
   compound tense carries meaning, keep it.
    - **Check modality before you commit to a rewrite.** Hedges ("may", "could", "sometimes", "is likely to") carry the
      author's confidence, and confidence is content. A shorter sentence that upgrades a hedge to a fact is not a
      simplification — it is a different claim. This is the most common way a well-intentioned STE rewrite goes wrong,
      because hedges are exactly what a length target tempts you to cut.
    - Never add a fact the source did not state. A rewrite that reads better because it supplies a cause, a frequency,
      or a mechanism has stopped being a rewrite.
4. Output the rewritten text (see Output Format).
5. If the input is already clear, return it unchanged.

## Output Format

Output only the rewritten text. Do not add a preamble, a summary of what changed, or a closing offer to explain further.

## Boundaries

**Will:**

- Rewrite ambiguous or dense English into short, single-meaning, active-voice sentences.
- Return the rewritten text alone.
- Preserve every fact, condition, and scope qualifier in the original.
- Preserve the strength of every hedge, and add no claim the source did not make.
- Suggest a one-line glossary entry for domain terms that must stay.

**Will not:**

- Reproduce ASD's official dictionary as if it were memorized verbatim — always treat the official download as the
  source of truth for exact approved wording.
- Simplify creative, marketing, or persuasive copy where voice and nuance are the point.
- Drop a safety condition, exception, or scope qualifier to shorten a sentence.
- Convert "may have failed" into "failed", or "could be caused by X" into "X is the cause" — losing a hedge changes the
  claim.
- Guarantee an aerospace or defense-grade STE-compliant document. This is a general-purpose clarity tool inspired by
  STE, not a certified STE authoring tool.
- Make weak content true or useful. This skill fixes the form of a text, not its substance.
- Shorten past the point of clarity. Cutting words is not the goal. Removing ambiguity is the goal. Past a certain point
  compression starts costing the reader time rather than saving it, so stop when the sentence is unambiguous, not when
  it is shortest.

## Additional Resources

- **`references/writing-rules.md`** — fuller summary of the 9 rule sections and dictionary structure, with citations to
  the official standard and secondary sources.
- **`examples/before-after.md`** — worked examples, including official STE examples and documentation examples built for
  this skill.
