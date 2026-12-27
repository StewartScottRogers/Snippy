<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-convert-dates

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 13 of 13 cases pass.

## Findings

1. Truth, fixed: a time a day or more before 1970 exits 5. Said, with a case.
2. Fitness, fixed: how to keep the result, and the warning about the input file, are added, with a case for a new file.
3. Checked, no change: the dates do not depend on the time zone or language of the machine.

2026-12-27, preview.4: snip json now answers dates as each system's own jq build does; the two cases that exit 5 on Windows are split by system.
