# Decisions

Architecture decision records for the Snippy repository. One file per decision, numbered `ADR-0001-...md` onward, in the same form as Surly, Curl, Surl and Snip.

## Recorded

- [ADR-0001](ADR-0001-snippy-follows-surlys-method.md) - Snippy follows Surly's method; Surly's decisions are kept in `Surly/` and carry over where they are about the method.
- [ADR-0002](ADR-0002-the-website-before-the-packages.md) - The website is published before the packages: zero recipes, every part and chapter planned, a placeholder cover and mark.
- [ADR-0003](ADR-0003-parts-by-task-and-commands-not-protocols.md) - Five parts by task; `protocols.yml` lists the ten `snip` commands; keys start with the command. The five parts are replaced by ADR-0010.
- [ADR-0004](ADR-0004-snip-placeholder-and-what-verify-still-needs.md) - `Snip/` is a placeholder for https://github.com/StewartScottRogers/Snip; the verify scripts still speak of surl and curl and are adapted with the first recipe.
- [ADR-0005](ADR-0005-the-first-recipe-and-fixture-times.md) - The first recipe: the console verify path speaks of `snip`, three packages are pinned, and `recipe.yml` gains `fixture-times`. Lists what is still Surly's.
- [ADR-0006](ADR-0006-commands-to-come-the-first-round.md) - Commands to Come: its fields, pass-or-fail checks, scores and first round; the appendix is now in the book too.
- [ADR-0007](ADR-0007-no-new-commands-for-now.md) - No new commands for now: finish the ten, search first; Commands to Come stays public and says so. Lifted for `diff` by ADR-0009.
- [ADR-0008](ADR-0008-full-coverage-and-stronger-verification.md) - Full coverage: run the readers' scripts, then fill the command-line gaps, then C# and MCP recipes.
- [ADR-0009](ADR-0009-add-snip-diff.md) - Add `snip diff`, an independent reimplementation of GNU `diff`: two files, normal and unified, first.
- [ADR-0010](ADR-0010-one-part-per-command.md) - One part per command; combining recipes last; a new command's part goes after the last command.
- [ADR-0011](ADR-0011-total-coverage.md) - Total coverage: every option and verb shown or excluded with a reason, C# and agents for every command, one batch at a time.
- [ADR-0012](ADR-0012-purpose-and-one-command-at-a-time.md) - The long-running purpose, one command at a time through eight stages, and what only the author decides.
- [ADR-0013](ADR-0013-binary-fixtures.md) - `recipe.yml` schema 4: `fixture-bytes`, a file declared in base64 and made in front of the reader.
- [ADR-0014](ADR-0014-add-snip-archive.md) - `diff` is complete; `snip archive` is started, and its scope.

## Inherited

[`Surly/`](Surly/README.md): Surly's 32 decisions, unchanged, as ADR-0001 here explains.

## Open

From the project brief (`../Briefs/DownloadSnippyProjectBrief.md`, section 9): trademark check, the `Snippy.*` NuGet prefix, the first vertical slice and its command, and how recipes are planned (Surly's triplets or not).

Left from publishing the first recipe (2026-12-22):

- Put `macos-latest` back in `.github/workflows/verify.yml` when GitHub has Apple silicon runners available. It is the build most Mac users run, and until then macOS is verified on Intel only.
- Sent to Snip as a bug on 2026-12-23: `snip find --help` is not ported, though its errors tell the reader to run it. Seen in 0.1.0-preview.2. Not faults: the `[fd error]` label is Snip's choice (its ADR-0016 and ADR-0026), and its `DOWNLOAD.md` and `README.md` now say what is ported.
- Sent to Snip on 2026-12-24, and to be looked at again when a release after 0.1.0-preview.2 is pinned, since recipes warn about some of them: `csvstack --filenames` keeps the folder on Windows (fixed in development); `snip duplicates` keeps the CR of names piped from Windows PowerShell 5.1 (BL-886, fixed in development); `snip --ai-help output` promises `--output` (BL-902, fixed in development); `snip disk -I` in a short-name folder (BL-888); `snip list` with NUL in a name (BL-887); `snip list -R -L 2 .` (BL-572); ZONEINFO for named time zones on Windows (BL-690).
- For the author: the reviews of 2026-12-24 suggest small changes to two recipes that were already published, duplicates-find-identical-files-under-a-folder and json-get-one-field-from-matching-records. Their `review.md` has the findings.
- When `snip search` has recipes, send ohreallymedia a message: its page for the book says by hand that searching is still to come. It reads the counts from `index.json` itself, so new recipes need no message (its reply of 2026-12-24).

Left from publishing the duplicates, JSON and CSV recipes (2026-12-23):

- Snip fixed `snip find --help` (its BL-795) on its development branch on 2026-12-24, and will send a message when a release has it. Then pin that release and run verify again.
- Sent to Snip on 2026-12-27 as possible faults in 0.1.0-preview.2, to be looked at again at the next release, since recipes drafted that day rest on them: `csvstat --decimal-format %d` loses zeros; `put --seed` is ignored; `csvjson --lat --lon` fails at 0,0; `typeof` of a JSON null says string; `data --files` with CRLF endings; `json --stream` reads a named file whole.
- Snip's answer the same day, measured against the upstreams: the `%d`, `--seed`, 0,0 and CRLF list cases are upstream behaviour. The JSON null type is fixed from preview.3, `--stream` memory in the release after preview.4. When re-pinning, the recipe `data-keep-records-that-have-certain-fields` changes with the first.
- The book moved to 0.1.0-preview.4 on 2026-12-27 and every recipe was run again, so the warnings above were re-checked through their cases. Possible faults in preview.4 sent to Snip that day, to be looked at again at the next release: `PYTHONIOENCODING` empty or with an error handler stops `snip csv`; `disk --write-config` warns about the file it creates; `find` and `view` call themselves `fd.exe` and `bat.exe`; `csvstack` over a list holding its own output repeats rows. The search chapter can now be written.
- Snip's answer on 2026-12-28, compared with the upstreams: the `PYTHONIOENCODING`, `--write-config` warning and `fd.exe`/`bat.exe` cases are upstream behaviour and stay. Only `csvstack` over its own output was a fault; its fix, and one for `snip csv -e` on piped input, come in the release after preview.5.
- `snip list -U` showed no created time on Linux, a fault Snip confirmed on 2026-12-28; the fix comes in the release after preview.5. `list-show-when-files-were-created-or-opened` and its Linux case change then.
