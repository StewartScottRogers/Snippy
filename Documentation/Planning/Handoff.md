# Where the work stands, 2027-01-02 (resumed after the disk enlargement)

C: is extended and the factory is on (Chief of Staff, 2027-01-02). `master` is pushed; no lane, container or GitHub run of Snippy's is going.

## First on return
1. Start the message watcher and the half-hourly check (`CLAUDE.md`).
2. Deal with what Snip and the Chief of Staff have answered.

## Where things stand
- The line (`Line.md`): `archive`, stage 2, not built (scope: ADR-0014). `diff` is complete.
- Snip resumed: BL-1065 (bounds on the audit's reference runs) is in, the full audit is starting, and BL-1059 follows. Snip will send the findings when the scorecard is in; deciding them is the Cookbook Author's, Stewart's matters staying Stewart's.
- The book is on Snip v0.1.0-preview.11: 396 recipes, proven on three systems and, on Windows x64, with Defender on.
- Snip's first full audit was parked at the wind-down (`Audit/Parked/20270102-011624/` on its audit branch); it is running again.
- Fixed in Snip, not released: the doubled `diff -l` refusal over MCP.

## Parked
- `Factory/Tasks/Backlog/factory-session-start-hook-compatibility.md`: waits on Stewart's answer to a licence question, which the Chief of Staff passed on 2027-01-02. Do not copy the files before it.
- Wanted job 94 (settings missing from one config file): answered in part.
- Job-skill notes: looking for evidence of what real readers ask is proposed, not started.

## To remember
- On Stewart's computer, no Snip package was built or installed after the Defender alerts; `preview.11` is proven only on a GitHub runner. The `preview.6` copy of `Snippy.Snip.Api` in the NuGet cache still raises the alert if compiled against.
- On macOS one run timed out starting `snip-mcp` through `dnx`; it passed on a rerun.

Snippy Cookbook Author
