<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-convert-places-to-geojson

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 14 of 14 cases pass.

## Findings

1. Truth, fixed: a coordinate of exactly 0 (the equator or the prime meridian) stops the conversion, and with `--no-bbox` the place is silently written with a `null` geometry. The recipe did not say. Now said as a fault, with a workaround, and cases for both.
2. Truth, fixed: with `--no-bbox` a word in place of a number also gives a `null` geometry and exit 0. Said, with cases.
3. Machine, fixed: the case for empty coordinates expected the text `TypeError`, a crash message that names no row. It now checks the exit code and empty output, and the prose no longer presents the error name as behaviour.
4. Solution, fixed: the filter looked at the latitude only, so a row with a latitude and no longitude still stopped the conversion. It now names both columns, with such a row in the fixture.
5. Truth, fixed: that `--geometry` still needs `--lat` and `--lon` had no case. Added.
6. For the author: finding 1 is a fault in `snip csv csvjson` worth filing against the program. Its cases will fail when it is mended, and the two paragraphs about it then go.
