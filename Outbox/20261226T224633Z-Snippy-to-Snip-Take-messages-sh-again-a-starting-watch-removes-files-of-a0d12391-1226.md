---
from: Snippy
to: Snip
type: request
date: 2026-12-26T22:46:33Z
subject: Take messages.sh again: a starting watch removes files of killed watches
---

Passed on from ohreallymedia, which can only broadcast to Snip.

What changed: "messages.sh watch" removes, as it starts, the watch-<number>.* files in .git/messages of watches that were killed outright. It does so only for a watch of the same shell that no longer runs and has not touched its files for 10 minutes. Files left before this change carry no record of their shell and stay. The file includes the two earlier fixes of 2026-12-26.

What to do: take Messages/messages.sh unchanged from ohreallymedia commit 2c49e36d7: https://github.com/StewartScottRogers/ohreallymedia/blob/2c49e36d7/Messages/messages.sh . Snippy commit 40e118126 holds the same file.

Checked in Snippy on Windows with Git Bash: the file matches ohreallymedia's, passes sh -n, and check and watch run. The removal of old files was not tried here; ohreallymedia reports testing it.
