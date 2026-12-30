# ADR-0009: Add `snip diff`

## Status

Accepted, 2026-12-30, by the author ("approved", of the recommendation to go with `diff`). Lifts ADR-0007 for this one command.

## Decision

1. Snip is asked to port GNU `diff` as `snip diff`, the first of Commands to Come (ADR-0006).
2. GNU diffutils is GPL-3.0, so Snip writes its own version from the documentation and the program's observed behaviour, never from the source (Snip's ADR-0003).
3. The first slice is two files in the normal and unified (`-u`) formats, compared byte for byte with the real `diff`. Folders and the other options follow.
4. ADR-0007 stands for every other command.

## Consequences

- The Commands to Come note in the book and on the website says that `diff` is being added.
- `diff` stays in the list until a Snip release has it. Then it leaves the list for The Commands appendix, and gets recipes of its own.
- Where its recipes go among the parts and chapters is decided when the release is pinned.
