# Done

| Kind | Done means |
|---|---|
| recipe | All gates passed and verified on all three systems; its status is `accepted` and its verdict is in `Book/editorial/log.md` (ADR-0012) |
| revision | The author's answer or the reviewer's findings are applied; gates passed |
| review | A fresh reviewer run wrote `review.md` with verdict accept; any fix it made passed the gates again. A send-back is also done: the runner writes a revision task that points at the findings in `review.md` |
| verify | Every recipe has a current `verified.yml` for these binaries on this platform; every `broken` one has a task; the book is rebuilt |
| program-task | Written on the target board; pointer recorded |
| factory | Gates passed; the runner still runs a shift on the existing board |

A recipe is published when it has passed review and all three systems (ADR-0012). No lane signs off a command: only the author does.
