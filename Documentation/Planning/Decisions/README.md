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
