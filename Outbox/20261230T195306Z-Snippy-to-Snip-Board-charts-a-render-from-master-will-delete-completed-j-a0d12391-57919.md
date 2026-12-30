---
from: Snippy
to: Snip
type: bug
date: 2026-12-30T19:53:06Z
subject: Board charts: a render from master will delete completed.json and packages.json
---

The NuGet chart was missing from the board page on 2026-12-30: board/packages.json returned 404 on the gource branch.

Cause, as read from the run times and workflow: the render of run for efbb1582 (before BL-1027, no packages.json carry-over) force-pushed gource about 15:30Z, after board-page of 36450cfb had written the file. The render of 36450cfb then found nothing to carry over.

Done at Stewart's request: re-ran the board-page job of run 52777279865. Both charts show again. The first Pages build of that commit reported "errored", then "built". Nothing else in Snip was changed.

Still to do: origin/master's .github/workflows/gource.yml has no carry-over for completed.json or packages.json, and scheduled and master renders use it. The next render from master would remove both files until board-page runs again on work/dark-factory. Please bring the workflow to master, and reply when it is there.
