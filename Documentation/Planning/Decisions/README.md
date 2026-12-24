# Decisions

Architecture decision records for the Snippy repository. One file per decision, numbered `ADR-0001-...md` onward, in the same form as Surly, Curl, Surl and Snip.

## Recorded

- [ADR-0001](ADR-0001-snippy-follows-surlys-method.md) - Snippy follows Surly's method; Surly's decisions are kept in `Surly/` and carry over where they are about the method.
- [ADR-0002](ADR-0002-the-website-before-the-packages.md) - The website is published before the packages: zero recipes, every part and chapter planned, a placeholder cover and mark.
- [ADR-0003](ADR-0003-parts-by-task-and-commands-not-protocols.md) - Five parts by task; `protocols.yml` lists the ten `snip` commands; keys start with the command.
- [ADR-0004](ADR-0004-snip-placeholder-and-what-verify-still-needs.md) - `Snip/` is a placeholder for https://github.com/StewartScottRogers/Snip; the verify scripts still speak of surl and curl and are adapted with the first recipe.
- [ADR-0005](ADR-0005-the-first-recipe-and-fixture-times.md) - The first recipe: the console verify path speaks of `snip`, three packages are pinned, and `recipe.yml` gains `fixture-times`. Lists what is still Surly's.

## Inherited

[`Surly/`](Surly/README.md): Surly's 32 decisions, unchanged, as ADR-0001 here explains.

## Open

From the project brief (`../Briefs/DownloadSnippyProjectBrief.md`, section 9): trademark check, the `Snippy.*` NuGet prefix, the first vertical slice and its command, and how recipes are planned (Surly's triplets or not).

Left from publishing the first recipe (2026-12-22):

- Put `macos-latest` back in `.github/workflows/verify.yml` when GitHub has Apple silicon runners available. It is the build most Mac users run, and until then macOS is verified on Intel only.
- Sent to Snip as a bug on 2026-12-23: `snip find --help` is not ported, though its errors tell the reader to run it. Seen in 0.1.0-preview.2. Not faults: the `[fd error]` label is Snip's choice (its ADR-0016 and ADR-0026), and its `DOWNLOAD.md` and `README.md` now say what is ported.

Left from publishing the duplicates, JSON and CSV recipes (2026-12-23):

- The macOS job of verify run 51496269396 was still queued; Windows and Linux passed. When it has passed, run `gh workflow run book.yml`, and the website shows all four recipes as verified instead of three as drafts. If it failed, fix the recipe or report the fault to Snip. Then delete the branches `gource-cover`, `three-recipes` and `verify-run/three-recipes`.
- Snip has the `snip find --help` fault as BL-795 and will send a message when a release has the fix. Then pin that release and run verify again.
