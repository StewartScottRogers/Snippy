<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# agents facts
Checked against: the pinned `snip` 0.1.0, 2026-12-24, Windows.

## Help
- `snip --ai-help`: the commands, each `ported` or `not yet ported`. `snip --help` lists `search` without that warning.
- `snip --ai-help <command>`: options, what is not ported, exit codes. `all`, `exit-codes` and `output` are accepted; two names, or `jq`, exit 2.
- `snip <command> --ai-help` is refused. `snip <command> --help` is the original's text (`json`), or not ported (`find`), or an error (`csv`).
- `snip --ai-help output` describes `--output text|json`; no command tried (`find`, `list`, `duplicates`, or before the command) accepts it.

## Not ported
- Exit 2 and `not yet ported from <tool>` on standard error. `find`, `json` and `data` name the option or verb.
- `disk` and `fuzzy` say `snip disk: not yet ported from gdu.` for one option, as if the whole command were missing.
- A misspelt option: exit 2 (`find`, `list`, `json`, `fuzzy`) or 1 (`disk`, `duplicates`, a verb of `data`), never with those words.
  The tip in the message may name an option that is not ported.

## Nothing found
- `find` 0, also when one of several folders is missing; `fuzzy` 1; `json` 0, or 4 with `-e`.
- In a pipe the last command's code counts; standard error still shows the first one's message.

## Recipes
Every key in chapter `02-agents` of part 05.
