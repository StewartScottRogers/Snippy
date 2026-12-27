# ADR-0006: Commands to Come, its fields, scores and first round

## Status

Accepted, 2026-12-26, by the author ("yes, go ahead with the research and the Commands to Come appendix"). Adapts Surly ADR-0024 for this book, as ADR-0003 item 4 planned.

## Context

ADR-0003 made `candidate-protocols.yml` become Commands to Come and left it empty. The appendix text still described Surl and Curl, its fields assumed URL schemes, and `book.adoc` did not include it, so only the website showed it.

## Decision

1. The file, the build's names and the website anchor stay, so that a fix in Surly's build can still be carried over.
2. Each entry has: `name`, `command` (a proposed `snip` command), `repository`, `version`, `licence`, `language`, `kind`, `what`, `why`, `scores`, `status` and `researched`.
3. A candidate must use no network, leave its source unchanged (or be portable as its read-only part), give output that can be compared byte for byte, and have a licence that allows a port. A copyleft licence allows one as an independent reimplementation (Snip's ADR-0003).
4. Scores are 1 to 10: use 40%, need 30%, open 15%, ease 15%. `open` is how freely Snip may follow the source.
5. `book.adoc` includes the appendix after The Commands.

## Consequences

- The first round has 18 candidates and 15 rejected. The top five are GNU diff, yq, hexyl, GNU strings and tokei.
- The scores are judgements, made without reading any upstream's source. The author may change any score or weight.
- Being listed puts nothing on Snip's board. Snip is asked when the author picks.
