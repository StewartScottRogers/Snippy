<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-read-a-large-file-piece-by-piece

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 6 of 6 cases pass.

## Findings

1. Fitness, fixed, serious: the Solution named the file, and `snip` then holds the whole file in memory, `--stream` or not. Measured on Windows with a 138-megabyte file: peak 446 megabytes by name, 53 megabytes through a pipe or `<` (a 34-megabyte file: 151 and 53). The Solution and every stream case now pipe the file in with `cat`, which `run.ps1` runs too. The memory figures have no case: a case cannot measure memory. Not measured on Linux or macOS.
2. For the author and the program: `snip` 0.1.0-preview.2 reading a named file whole looks like a fault of Snip, not of jq. If it is fixed, the Solution can name the file again.
