<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: disk-list-every-folder-to-a-depth

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass. Linux and macOS were not run in this review.

## Findings

1. Fixed, Truth (4): the size of the third-level file could have been missing from its folders and the Solution case would have passed. The pattern now requires it in `img`, `web` and `work`.
2. Fixed, Truth (4): the prose did not say what happens without `-n` in a terminal. It now says the command exits 2 there. Checked by hand in a console window; the case uses `--interactive`, since a case has no terminal.
3. Reader (8): the note that Windows reports lengths with or without `-a` is in `disk-see-what-fills-a-folder`, not here.

2026-12-27, preview.4: gdu's terminal screen is now ported, so the case `the-screen-is-not-ported` is removed (it hung) and the text says what `-n` is for. The screen itself is not tested.
