# `snip diff`: what to know before writing

Preview.11 takes `-l` (not on Windows, no `pr`; the MCP server refuses it) and `--no-dereference`; of GNU diff's help only `--speed-large-files` is refused (`Original/Diff/SCOPE.md` at the tag). The notes below are from preview.9.

From Snip's answers of 2026-12-31 about preview.9. Not yet measured here: try each against the released package before claiming it. Scope: `Original/Diff/SCOPE.md` in the Snip repository.

- Not taken: `-l`, `--no-dereference`, `--speed-large-files`. `--help` and `--version` write Snip's own words.
- Exit codes 0, 1, 2. From the .NET API, 1 is a normal result. Over MCP, `isError` is false for 0, 1 and 2.
- MCP tool `snip_diff`, with `arguments` and `standardInput`; `-` reads `standardInput`, and nothing when none is given. No folder restriction. Over 500,000 characters of output is a tool error with none of it. A call ends after 2 hours.
- Byte-compared cases: give `-u` and `-c` `--label` twice (header times are local); names in a folder comparison are joined with `/`; LF input; ASCII names and text; `--color=always` or `never`; UTF-8 only.
- Worth a warning: `-Z` in a UTF-8 locale ignores more than GNU diff; `-y` and `-t` count some wide and combining characters differently; `-I` and `-F` have a 5 second limit per match, not per run; on Windows an operand with `*` ends "Input/output error".

## Re-pinning from preview.6

New command `diff`. API: `standardInput` is null by default and `""` is empty piped input; `RunAsync` returns before the command ends; every cancelled command throws `OperationCanceledException`. MCP: a given `standardInput`, even empty, is piped input. Both: `list` with no path lists the working folder; `fuzzy` and `csv` no longer take a missing standard input for a terminal. Snip reports no other change to output or exit codes.
