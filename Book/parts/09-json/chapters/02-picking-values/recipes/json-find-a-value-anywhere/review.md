<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-find-a-value-anywhere

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: a search for a long number also finds another that differs only at the end. Warned, with a case.
2. Fitness, fixed: the recipe looked up numbers only. `--arg` for a text is added, with a case.

## Review of the preview.11 changes, 2027-01-01

Verdict: accept with minor findings, fixed by the reviewer

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

1. "Compared exactly" had only a case that finds nothing, which a search unable to find any long number would also pass. Case `long-numbers-found` added; it has not yet been run (item 4).

One case added.

Snippy Lane Reviewer
