<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: disk-ignore-folders-listed-in-a-file

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of `REVIEW.md`, on 2026-12-28. Verified against Snippy.Snip 0.1.0-preview.4 on Windows: 13 of 13 cases pass. The same cases were also run on Linux, in a .NET SDK container, and passed; macOS has not run them.

## Findings

1. Fixed, truth (4): that a relative name in a settings file is looked for where the command runs had no case able to tell it from "beside the settings file". A case with the settings file in another folder was added.
