# The SessionStart hook meets the compatibility standard
key: factory-session-start-hook-compatibility
kind: factory
depends: []
status: ready
## Why
ohreallymedia's Standards/Compatibility.md (Stewart, 2027-01-01). The one thing here that plugs into a host is the
SessionStart hook in .claude/settings.json (`messages.sh sync`). It has a 60-second limit and never fails the start
(`|| true`), but it is not a separate front door, it does not say which tool is off line or how to turn it off, it
never turns itself off after three failures, no one switch turns it off, and no test injects faults into it.
## Acceptance
- [ ] A failure says which tool is off line, why, that Claude Code works as normal, and how to update it or turn it off
- [ ] After three failures it turns itself off until reset; the shared outside switch turns it off
- [ ] Tested with faults (missing script, missing git, hang, garbage) on the shared kit from AgentJig.Claude
- [ ] Start scripts left alone until holding back host updates is shared
## Log
- 2027-01-01 Snippy Cookbook Author: filed. Messages/ is shared by every repository, so a change to it is made in all together.
- 2027-01-01 Snippy Cookbook Author: the off switch is named in the standard (point 3): %LOCALAPPDATA%\darkfactory\tools-off, or ~/.local/share/darkfactory/tools-off without LOCALAPPDATA. The hook must read it.
- 2027-01-02 Snippy Cookbook Author: the kit and `session-sync` now exist (AgentJig.Claude `compat/`, `hooks/session-sync/`). They are Apache 2.0, and Stewart's answer of 2027-01-01 covers the ScOWL repositories only; asked the Chief of Staff to put the licence question for Snippy to Stewart. Do not copy them until the answer is in.
