<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: disk-save-a-scan-and-read-it-later

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass. Linux and macOS were not run in this review.

## Findings

1. Fixed, Truth (5): the prose said that the file holds the space each file takes on disk. In a scan made on Windows that figure is the length again. The prose says so now, and a Windows case shows it.
2. Fixed, Truth (4): the prose did not say what happens without `-n` in a terminal. It now says the command exits 2 there. Checked by hand in a console window; the case uses `--interactive`, since a case has no terminal.
3. Fitness (1): the save command is a `setup:` line, and the build prints those at the head of the Solution block, so the reader sees both commands in order.
4. `server.json` is written by hand in the form of a scan, as the comment in `recipe.yml` says. The prose tells it as a scan from another computer.

2026-12-27, preview.4: gdu's terminal screen is now ported, so the case `the-screen-is-not-ported` is removed (it hung) and the text says what `-n` is for. The screen itself is not tested. `-s` with `-o` is now ported: it saves the total alone. The case `a-total-is-not-saved` is replaced by two cases that show this.

2026-12-29, `--db` and `-r` added. Fixed, Truth: the case fixed folder sizes that other cases here leave loose across systems; it now asks for the same listing three times over. `--read-from-storage` is run too. The paragraph moved above the advice on when not to save. Run on Windows only. Accept, pending the author.

Accepted by the author on 2026-12-29.
