# ADR-0007: No new commands for now

## Status

Accepted, 2026-12-27, by the author ("No more new imports. Lets get what we have working", then "yes, approved, and keep the appendix public with that note").

## Decision

1. Snip stays at its ten ports. No new ones are asked for; some may come later.
2. The work is to finish the ten and fix their faults, `snip search` first, and then to move the book to each release and write the search chapter.
3. Commands to Come (ADR-0006) stays public, in the book and on the website, and says that no new commands are planned for now.

## Consequences

- The request for yq, hexyl and xq, sent to Snip on 2026-12-27, is withdrawn.
- Lifting this needs the author. When it is lifted, remove the note from `Book/build/build.py` and `Book/build/site.py`.
