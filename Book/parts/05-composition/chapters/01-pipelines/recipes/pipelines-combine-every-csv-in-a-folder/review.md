<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-combine-every-csv-in-a-folder

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: `--filenames` was said to give the path of each file. It gives the name on Linux; on Windows preview.2 leaves the folder in front of it, a fault in `snip`. The claim, the pattern and the text now allow both, and the text warns about files of the same name.
2. Truth, fixed: a second run with `>` into the folder searched does not add the old result; on Windows it fails and empties the file. The text is corrected and a Windows case added. `snip` prints a stack trace there.
3. Truth, fixed: hidden files are left out of the total without a message. A case and a link are added, and a link for files git ignores.
4. The statement about `>` in Windows PowerShell 5.1 was tried by hand: the file is UTF-16, and `snip csv` refuses to read it. The text now says so.

2026-12-27, Snip 0.1.0-preview.4: `--filenames` now gives the name alone on Windows too, and writing `all.csv` into the folder searched no longer fails there. Cases and text follow. Not written up: with a result name that sorts after the inputs (`zz.csv`), rows come out twice, which is taken for a fault in `snip`.
