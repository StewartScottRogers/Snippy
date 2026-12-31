<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-turn-seconds-into-dates

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 3 of 3 cases pass. Linux and macOS were not run in this review.

## Findings

1. Truth (5): "late in the evening... the next day's date" holds only west of UTC. Reworded.
2. Reader (13): milliseconds, a common form of timestamp, give a date in the year 57971 with exit 0. Added the warning and case `milliseconds-are-read-as-seconds`.

Accepted by the author on 2026-12-28.
