# ADR-0012: A long-running purpose, and one command at a time

## Status

Accepted, 2026-12-31, by the author ("approved. Make sure to slip in a little research when the pool of new commands get small"). Replaces, where they differ, item 6 of ADR-0011 and the last paragraph of ADR-0008: the author no longer accepts batches.

## The purpose

"Any job a person or an AI agent has with local files and data has an answer here that is proven to still work."

## One command at a time

No command starts until the one before it has passed every stage and the author has said it is complete.

| Stage | Where | Done when |
|---|---|---|
| 1. Start | Snippy | The author says to start it; its licence is confirmed and its scope written, with anything left out and why |
| 2. Create | Snip | Built to that scope |
| 3. Test | Snip | Full line and branch coverage; every option has a test that would fail if the option did nothing; output compared with the original program |
| 4. Audit the program | Snip | An auditor that built none of it has looked for faults and gaps, and the findings are fixed |
| 5. Release | Snip | On nuget.org |
| 6. Recipes | Snippy | Every option used by a case that would fail without it, or excluded with a reason; common jobs answered; C# and AI-agent recipes; all passing on Windows, Linux and macOS |
| 7. Audit the recipes | Snippy | An AI that wrote none of them has looked for faults and gaps, and the findings are fixed |
| 8. Sign-off | The author | Shown the evidence and asked; only a yes marks it complete |

A fault in the program, found in a later stage, sends the command back to stage 2; a fault in a recipe is fixed where it is. A command waiting on a release or an answer still holds the line.

The line is for new commands. The ten earlier ones are not in it. What is worked on, first first: a published recipe that is broken; the command in the line; while the line waits on others, the order of work below.

## Rules

1. The author decides two things for each command: start it, and call it complete. Changes to the purpose, and anything that cannot be undone, are also the author's.
2. Work that passes independent review and all three systems is published without waiting for the author. A recipe's `accepted` status, and its line in `Book/editorial/log.md`, now record that; neither means the author read it.
3. "Complete" must stay true. A finished command that a new release breaks is reopened and goes ahead of new work.
4. The next command is the one that answers the most jobs on the wanted list that have no answer. It is suggested, and waits for the author's yes.
5. The pool: when fewer than 10 candidates remain in `Book/references/candidate-protocols.yml`, do a research round that brings it to at least 20, without waiting to be asked (ADR-0006 says what a candidate needs).
6. Every status answer opens with the scoreboard: the command in the line, its stage, what is proven and what waits on the author.

## Order of work from here

1. `snip diff` is the first through the line.
2. The `search` recipes of ADR-0011 are published once they pass.
3. Re-pin to Snip preview.7 when `Snippy.Snip.Api` is listed.
4. Make the wanted list, and test whether an AI agent can find the right recipe from the job alone.
5. Bring the ten earlier commands to the same standard, one at a time; they do not hold up `diff`.

## Consequences

- Recipes of an unfinished command can be read before the author has signed it off.
- The `search` recipes of ADR-0011 made options count when a case names them. Stage 6 asks more; `search` is not complete until checked to it.
