# Where the work stopped, 2027-01-02 (wind-down for the disk enlargement)

Stewart, 2027-01-02: "I need to complete all current work and do not start new work." Nothing of Snippy's is half done: `master` is pushed, no task is in `Factory/Tasks/Doing/`, no lane, container or GitHub run is going.

## First on return
1. Start the message watcher and the half-hourly check (`CLAUDE.md`).
2. Tell Snip to carry on: BL-1065 first (memory, time and input bounds on reference runs, before any audit runs again: a runaway `mlr` took 12.7 GB), then BL-1059, the start of building `archive`.

## Where things stand
- The line (`Line.md`): `archive`, stage 2, not built (scope: ADR-0014). `diff` is complete.
- The book is on Snip v0.1.0-preview.11: 396 recipes, proven on three systems and, on Windows x64, with Defender on.
- Snip's first full audit is parked, no findings filed (`Audit/Parked/20270102-011624/` on its audit branch). Its findings will be the Cookbook Author's to decide.
- Fixed in Snip, not released: the doubled `diff -l` refusal over MCP.

## Parked
- `Factory/Tasks/Backlog/factory-session-start-hook-compatibility.md`: waits on the shared test kit in AgentJig.Claude.
- Wanted job 94 (settings missing from one config file): answered in part.
- Job-skill notes: looking for evidence of what real readers ask is proposed, not started.

## To remember
- On Stewart's computer, no Snip package was built or installed after the Defender alerts; `preview.11` is proven only on a GitHub runner. The `preview.6` copy of `Snippy.Snip.Api` in the NuGet cache still raises the alert if compiled against.
- On macOS one run timed out starting `snip-mcp` through `dnx`; it passed on a rerun.

Snippy Cookbook Author
