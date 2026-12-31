<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-keep-records-that-have-certain-fields

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 14 of 14 cases pass.

## Findings

1. Truth, fixed: the recipe offered `is_not_empty` to require a value, but a JSON `null` passes it. Said, with a case. Miller treats a JSON null as empty, as far as the reviewer recalls (not checked here), so this may be a fault in the port, for the author to decide whether to file.
2. Reader, fixed: a name inside a nested object does not match `a.b`. Said, with a case.
