# Review: find-rename-files-in-bulk

Verdict: accept, after fixes by the reviewer. Lint clean; verify (snip 0.1.0-preview.6) passes on Windows.

Fixed:

1. `run.ps1` ran the Solution's `mv` on Windows (see the build change in the review of find-delete-the-files-found).
2. A folder named like `album.jpeg` was renamed. `--type f` added, with a fixture.
3. `-x` ran renames in parallel, so two sources wanting one name could race past `mv -n` on a system whose `mv` checks before it renames. `--threads 1` added.
4. `mv -n` moves a file into a folder that has the new name. The prose now says so and gives a search to run first, with cases.
5. PowerShell read accented names wrongly; the line now sets UTF-8, with a case. Git's `mv` claim had no case: added (confirmed, it renamed `r1.jpeg` when asked for `r[1].jpeg`).
6. Added: hidden and ignored files keep their names.

Not run: Linux and macOS, including the cases for `two-names-for-one` and `a-folder-with-the-new-name` (the latter tried by hand with GNU `mv`). BSD `mv` is unchecked. Changing only letter case is outside the recipe.

Snippy Lane Reviewer
