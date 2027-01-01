# ADR-0013: A recipe can declare a binary fixture

## Status

Accepted, 2027-01-01.

## Context

`fixtures:` holds text, written as UTF-8. No recipe could convert an Excel sheet to CSV, test `in2csv`'s Excel options, or read a UTF-16 file with its byte-order mark, which begins with bytes that are not UTF-8.

## Decision

1. `recipe.yml` schema 4 adds `fixture-bytes:`, a map from a path to the file's bytes in base64. It is for the recipe as a whole, not for one case. A path is not under both `fixtures:` and `fixture-bytes:`; `fixture-times:` may name either.
2. A file holds 1 to 4096 bytes, so that a reader sees all of it in the Solution.
3. The file is made in front of the reader, as every fixture is: `base64 --decode` from a heredoc in the book and `run.sh` (the spelling both GNU and macOS take), `[IO.File]::WriteAllBytes` in `run.ps1`. `verify.py` writes the same bytes, and `build.py` writes the file into the recipe folder, where it is committed.
4. The agents' record is version 2.1 and gains `fixtureBytes`. The Markdown for agents shows the base64.
5. `build/make_workbook.py` makes the Excel workbooks with Python's standard library. `recipe.yml` holds the bytes and is what counts; another zlib may compress the same sheets differently.
6. Base64 says nothing to a reader, so the Discussion says what each such file holds, and cases prove it.

## Consequences

- A script for a recipe without `fixture-bytes` is unchanged.
- The `.sh` form needs the `base64` program, which Linux, macOS and Git for Windows have.
- `expect: files` still compares text only: no case can yet assert the bytes a command writes.
