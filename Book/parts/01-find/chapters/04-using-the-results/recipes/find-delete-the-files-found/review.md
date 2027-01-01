# Review: find-delete-the-files-found

Verdict: accept, after fixes by the reviewer. Lint clean; verify (snip 0.1.0-preview.6) passes on Windows.

Fixed:

1. `run.ps1` ran the Solution's `rm` on Windows, which the recipe says not to use. `Book/build/build.py` now prints a warning there instead, for a Solution not meant for Windows that runs `rm`, `mv` or `rmdir`.
2. Without `--type f`, a folder whose name ends in `.old`, or an old folder holding new files, was listed. `Remove-Item` offers to delete such a folder with everything in it. `--type f` added, with a case.
3. PowerShell read names with accented letters wrongly, so `Remove-Item` did not find them. The lines now set the output encoding to UTF-8, with cases.
4. Git's `rm` also expands braces: asked for `a{1,2}.old` it removed `a1.old` and `a2.old`. Cases added and the prose says so, Git Bash included.
5. Added: the delete is a second search; hidden and ignored files are left; `--extension log` for logs.

Checked: junctions are not followed, and an empty junction is not listed as empty (probed on Windows); names with a space or a leading hyphen; no match runs nothing.

Not run: Linux and macOS, so the Solution itself has run only by hand with Git's GNU `rm` on the recipe's own files. The generated "Verified on windows" note sits under a Solution that verify skips on Windows.

Snippy Lane Reviewer
