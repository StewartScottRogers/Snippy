<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Audit: the `find` and `list` parts

Stage 7 (ADR-0012), 2027-01-01, by an AI that wrote none of the recipes. Both parts read as a whole: 30 `find` and 32 `list` recipes. Against `snip` 0.1.0-preview.6 on Windows only: Linux and macOS were not run.

## High

| # | Finding | Fixed |
|---|---|---|
| 1 | `find-files-not-changed-for-a-year`: case `two-years` would have broken on 2027-06-10, when a fixture dated 2025-06-10 turned two years old. | Yes: replaced by `30y` against a file dated 1990 |
| 2 | `list-count-lines-of-code`: silent about what is counted. Hidden and Git-ignored files are skipped, dependency folders such as `node_modules` are counted, and `-a` and `-I` change nothing. A reader would trust inflated figures. | Yes: text and two cases |
| 3 | `list` had no AI-agent recipe (ADR-0011, item 5), although `snip_list` exists. | Yes: new recipe `mcp-get-an-overview-of-a-folder`, not yet reviewed |

## Medium

| # | Finding | Fixed |
|---|---|---|
| 4 | `list-a-folder-as-a-tree` implied `-L` works only with `-T`, and `list-every-folder-below` that `-R` cannot be limited. `-L` does limit `-R`, counting each part of the path typed. | Yes: text and three cases |
| 5 | `list-the-largest-files-first` said `snip list` does not add up folders; `--total-size` does on Linux and macOS. | Yes |
| 6 | `find-files-by-part-of-the-name` sent a search of file contents to `fuzzy-find-a-line-from-a-few-letters`. | Yes: now `search-find-text-in-a-folder` |
| 7 | `find-files-with-a-regular-expression`: `--full-path` matches the folders above the one searched as well; not said. | Yes: text and case |
| 8 | Cases that passed although an option did nothing: the second `-S` in `both-limits`; `-e` in `one-afternoon-of-one-kind`. | Yes: both replaced |
| 9 | `find-match-a-name-exactly-or-by-several-patterns`: "hidden and ignored ones included" for `-H -I` had no hidden or ignored file; the first pattern of the `--and` solution changed nothing. | Yes: three cases and a fixture |
| 10 | `list-leave-out-what-git-ignores`: silent that `.ignore`, which `snip find` obeys, is not read. | Yes: text and case |
| 11 | No recipe for a common job: which files in this folder have changed (`--git` was one case in a recipe about columns). | Yes: new recipe `list-see-git-status`, not yet reviewed |

## Low

| # | Finding | Fixed |
|---|---|---|
| 12 | `csharp-show-a-folder-as-a-tree` did not spell out ASCII. | Yes (prose only; see below) |
| 13 | Two `list` recipes had an unrelated See Also about hidden files. | Yes |
| 14 | `find-stop-early-or-answer-yes-or-no` and `find-match-a-name-exactly-or-by-several-patterns` both use `--quiet` and did not link each other that way. | Yes: link added |
| 15 | `list-the-largest-files-first` and `list-exact-sizes-and-dates` both carry the same 1,234-byte rounding case. | No: harmless |

## Needs a new recipe or work elsewhere

- Delete what a search found, with the list read first (wanted jobs 10 and 71). It needs a delete command for each system, so it was not written in passing. `find-empty-files-and-folders` tells the reader to look first and stops there.
- Rename files in bulk (jobs 31 to 33): `--format` only prints a plan.
- `-t x` (files that can be run) has no recipe.

## For the program (Snip)

- `list --code` takes no notice of `-I` or `-a`.
- `list -R -L` counts the components of the path given, so the same depth differs between `project` and `project/src`.

## Not verified here

- `csharp-show-a-folder-as-a-tree` does not build on this machine: Windows Defender blocks `Snip.Csvkit.Sqlite.UnitLibrary.dll` of `Snippy.Snip.Api` 0.1.0-preview.6 as potentially unwanted software. Only its prose changed. Its local `verified.yml` now says `broken` for that reason.
- The new and changed cases have not run on Linux or macOS. The cases in `list-see-git-status` that run `echo` in setup are the ones to watch.
- `find-files-not-changed-for-a-year` now sets a 1990 time on a file; not tried on Linux or macOS.

Snippy Lane Reviewer
