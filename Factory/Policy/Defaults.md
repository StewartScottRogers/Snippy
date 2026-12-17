# Defaults: what the factory decides for itself

A lane never asks a question. When it reaches one of these decisions it applies the default, writes "default taken: <which>" in the task's Log, marks the output `decision-pending`, and appends the question to `../Decisions-Inbox.md` with the task key. The author's later answer, if different, becomes a revision task. A decision not listed here is taken on the most reasonable reading and listed here afterwards by the lane, as a new row, so the list grows with the work.

| Decision | Default |
|---|---|
| Which tier a recipe belongs in | The part of the command it uses (ADR-0003): find, list → files; search, view, fuzzy → contents; duplicates, disk → storage; csv, json, data → data; several commands together, or an agent → composition |
| Which chapter | The existing chapter whose task matches; if none, a new chapter named for the task, not the protocol |
| The recipe's title | A verb phrase naming the task, under eight words, no protocol acronym unexpanded |
| A failing case: program or book | The program, if the upstream utility or Snip's own documentation agrees with the recipe's claim; otherwise the book. Write the reasoning in the Log |
| Which program a fault belongs to | Snip: there is one program. Name the command and its library (`Snippy.Fd`, ...) in the task |
| A claim with no source | Not written. A case is written instead, and the claim follows what the case proves |
| Whether a protocol is stable enough to move forward from new-protocols | Released in both programs and verified on all three platforms against those releases |
| A reference whose licence allows archiving | Archive it. Otherwise record the key and address only |
| Something the schema cannot express | Do not improvise in the prose; park the task and write a factory task proposing the schema change |
| Conflicting instructions between files | `Book/AI.md` over `Policy/`, `Policy/` over a task, a decision record over all three; then the newest |
| Anything irreversible outside this repository (a release, a deletion, a public post) | Never by default. Park the task; inbox the question |
| A published page warns about a program fault that a later release may fix | The warning names the last version seen with the fault; a re-pin past it stops the build until someone checks the new version |
| A factory task would be better for a change outside what a mechanic may change | Leave that file unchanged, say so in the task's Log, and inbox the question |
