<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-files-that-are-not-plain-text

Verdict: accept, with minor findings fixed by the reviewer

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-31. Verified on Windows against Snippy.Snip 0.1.0-preview.6: all cases pass. Linux and macOS were not run.

## Findings

1. Truth, fixed: the -g and --sort path sentence had no case; removed, with both from snip-options.
2. Truth, fixed: a folder search is silent only when the zero byte comes before the match is read; a match far ahead of it is printed with a warning. Sentence narrowed.
3. Machine, fixed: by-default did not prove that no line is printed; anchored.
4. Truth, fixed (--pre cases, added later): only-some-files would pass if --pre-glob stopped --pre altogether; added matching-files-go-through.
5. Machine: the --pre cases pass with Windows sort.exe (CRLF output) or a GNU sort first on PATH. The three exclusion reasons are rightly removed.
6. Fitness, for the author: --pre is not about zero bytes, the recipe's Problem; it may sit better elsewhere.
