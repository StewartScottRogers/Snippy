# ADR-0011: Total coverage

## Status

Accepted, 2026-12-31, by the author ("approved", of the plan below). Continues ADR-0008.

## Decision

Everything a reader can do with `snip` is shown by a recipe, or left out for a stated reason.

1. Options and `data` verbs: a new recipe only for a real task; a minor option is another case in an existing recipe.
2. An option that several `csv` tools share is shown once, in the tool where it matters most.
3. The reasons in `coverage-excluded.yml` are checked again, and anything newly left out gets one.
4. Each command is also read for common tasks with no recipe.
5. Each command has at least one C# and one AI-agent recipe.
6. Work goes in one batch for each command, `search` first. Another AI reviews it, it passes on Windows, Linux and macOS, and the author accepts it before it is published.
7. It is written against the pinned release. `snip diff` waits for a release that has it.

## Where it started

With 0.1.0-preview.6, 263 of 780 options and verbs were run by no case: 194 in the `csv` tools (39 distinct), 47 in `search`, 13 in `list`, 9 elsewhere.
