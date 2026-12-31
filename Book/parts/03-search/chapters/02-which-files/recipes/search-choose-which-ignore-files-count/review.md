<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-choose-which-ignore-files-count

Verdict: accept, with minor findings fixed by the reviewer

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-31. Verified on Windows against Snippy.Snip 0.1.0-preview.6: all cases pass. Linux and macOS were not run.

## Findings

1. Truth, fixed: rules-from-above searched shop/vendor/.., which is shop itself; it now searches a folder below the rules.
2. Truth, fixed: added controls for --no-require-git and --ignore-file-case-insensitive.
3. Truth, fixed: --no-ignore-exclude was excluded as untestable, but a case fixture can carry .git/info/exclude; covered.
