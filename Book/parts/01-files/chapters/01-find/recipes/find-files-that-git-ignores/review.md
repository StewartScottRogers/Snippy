<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-files-that-git-ignores

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Fixed, truth (4): that `--hidden` opens the `.git` folder was claimed, and the case showed only the folder. It now finds `HEAD` inside it.
2. Reader: the Solution's setup needs Git, and `run.sh` makes a repository in `project`. Running it inside another checkout leaves a nested repository there.

2026-12-27, preview.4: on Linux and macOS a dot-only pattern now exits 1 with a hint, as in fd; the claim is split by system.

2026-12-28, the six added cases and the paragraph on four narrower options: accept, with one finding fixed. Reviewed by an AI that did not write them; verified on Windows against Snip 0.1.0-preview.6, where every case that runs here passes. "Does the opposite of the repository rule" was unclear; it now says that `--no-require-git` follows `.gitignore` outside a repository too. Each added case fails or differs without its option, or is paired with one that does.

Accepted by the author on 2026-12-29.
