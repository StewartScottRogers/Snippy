<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: agents-recognise-a-part-not-yet-ported

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: the text said that a spelling mistake exits 2, which holds for `snip find` and not for a verb of `snip data`, which exits 1. The case was there; the text now agrees with it.
2. Some thirty options of fd that are not ported were tried. All give the words `not yet ported`.

2026-12-27, Snip 0.1.0-preview.4: `--size`, `snip search` and the `split` verb are now ported, and `disk --show-disks` answers differently. The recipe uses other parts that are still missing. Cases and Discussion are rewritten and need a fresh review.

## Fresh review, 2026-12-27

Verdict: accept

Reviewed by an AI that did not write the rewrite, against all 14 items of REVIEW.md. Verified on Windows against Snippy.Snip 0.1.0-preview.4: all cases pass. Linux and macOS not run.

1. Truth, fixed: that `--gen-completions` is not ported had no case. One is added.
2. Truth, fixed: "the other commands answer in the same way" claimed more than the cases, and `snip disk` does not. It now names `snip json` alone.
3. Reader, fixed: `--icsv --ocsv` and `-np` were not explained, and CSV (comma-separated values) was not spelled out.
4. Fitness, fixed: "`snip disk` itself works" now says `snip disk -np`. `snip disk --interactive` alone opens a screen that waits for keys, which would hang an agent.
5. The plan row listed `search`, which the recipe no longer uses; it now lists `data` and `find`.

2026-12-28, preview.5: `--nr-progress-mod` is ported now, so the example of a missing option is `--zstdin`.

2026-12-28: Snip 0.1.0-preview.6 ported `--zstdin` and the `disk` options the cases used, so the examples are now `json --run-tests` and `find --gen-completions`; not reviewed again.
