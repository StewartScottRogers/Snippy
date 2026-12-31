# ADR-0010: One part per command

## Status

Accepted, 2026-12-31, by the author ("yes, one part per command, new commands go at the end"). Replaces item 1 of ADR-0003.

## Context

Five parts by task each mixed unrelated commands, and there was no rule for where a new command goes.

## Decision

1. One part for each command, `01-find` to `10-data`, in the order of `Book/references/protocols.yml`.
2. A recipe that uses one command is in that command's part, in chapters by task, then `from-csharp` and `for-ai-agents`.
3. Recipes that use several commands, or are about `snip` as a whole, are in the last part, `90-combining`.
4. A new command gets the next number, after the last command and before `90-combining`. Existing parts keep their numbers.
5. A recipe's `tier` stays the name of its part; the list of tiers is read from the part folders.

## Consequences

- Recipe keys and addresses do not change. Part and chapter addresses and numbers change once.
- Six C# and agent recipes that name only one command, but are about `snip` as a whole, are in `90-combining`.
- With many commands, the website may group the parts into families. The book's structure would not change.
