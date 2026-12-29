<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-fix-latin-1-text

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 4 of 4 cases pass. Linux and macOS were not run in this review.

## Findings

1. Truth (5): "`latin1-to-utf8` converts values and names" is false. Neither verb converted a CSV heading. Fixed, with case `headings-are-not-converted`. The verb's help says it converts record strings, so this may be a fault to file.
2. Reader: a character that Latin-1 lacks turns the whole value into `(error)` with exit 0. Added, with case `no-such-letter`.
3. Open, for the author: a file from an old Windows program is often Windows-1252, not Latin-1. Run by hand, `latin1-to-utf8` turned its curly quotation marks and euro sign into invisible control characters. The Discussion does not say so, because the fixtures are text and cannot hold those bytes for a case.
4. Fitness (3): the Solution makes its own Latin-1 file and reads it back; a reader with an old file needs only the second command. Left as it is, since every file must be made in front of the reader.

Accepted by the author on 2026-12-28.
