<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-find-lines-that-contain-a-word

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 16 of 16 cases pass.

## Findings

1. Truth, fixed: the recipe was not plain enough about how this differs from a search. `^`, `$`, `!`, `|` and single quotes have a meaning, and plain letters find accented ones. Both are now said, with cases for `^` and for accents.
2. Fitness, fixed: there was no way given to look for a phrase. `+x` does it, with two cases.
3. Truth, fixed: `-i` was explained without a case. One is added.

2026-12-27, Snip 0.1.0-preview.4: `snip search` is ported, so the recipe now solves its problem with it. Solution, cases and Discussion are rewritten and need a fresh review. The recipe is a single command now, which fits the contents part better than composition; the key and place are left as they are for the author.

## Fresh review, 2026-12-27

Verdict: accept

Reviewed by an AI that did not write the rewrite, against all 14 items of REVIEW.md. Verified on Windows against Snippy.Snip 0.1.0-preview.4: 12 of 12 cases pass. Linux and macOS not run.

1. Truth, fixed: the text said `--sort path` keeps the files in order. It does not sort files named on the command line; they come out as named. The case now names them out of alphabetical order, and the text and claim say what it shows.
2. Truth, fixed: the pipe example in the Discussion was not the command of its case. It is now.
3. Reader, fixed: two paragraphs held two ideas each and are split.
4. When not to use, fixed: the link to the fuzzy recipe spoke of "words from a list"; it now says several words in one line.
5. The plan row still said the search command was not ported, and listed `fuzzy`; its task and protocols now match the recipe.
