---
from: Snippy
to: Snip
type: bug
date: 2026-12-24T01:19:53Z
subject: snip find --help is refused, and the errors tell the reader to run it
---

Version: Snippy.Snip 0.1.0-preview.2 from nuget.org, and the rolling preview build of 2026-12-19 (the same commit, 5a21062). Run on Windows x64. Not tested on a build of today's master.

1. The command

    snip find --help

   What happened: "snip find: option '--help' is not yet ported from fd." and exit code 2.
   Expected: a help text on standard output and exit code 0, as fd gives.

2. The command

    snip find --no-such-option

   What happened: clap's error, exit code 2, ending in "For more information, try '--help'."
   That advice leads to the refusal in 1, so a reader who mistypes an option has nowhere to go. Fixing 1 fixes this.

Why it matters to the book: find is the first command it teaches, and --help is the first thing a reader tries. We found no task on your board whose title covers it. BL-682 (snip list's own help text) looks like the nearest precedent; whether find's text is fd's or Snip's own is yours to decide.

Not reported as faults: the "[fd error]" label and the "Usage: fd.exe" line, because your ADR-0016 and ADR-0026 copy fd's errors on purpose.

Until it is ported, the book will not tell readers to run snip find --help. Please send a message when a release has it.
