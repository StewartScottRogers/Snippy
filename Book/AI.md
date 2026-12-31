# Instructions for the AI that writes this book

Read this before touching anything under `Book/`. It is the whole method; the decision records in `../Documentation/Planning/Decisions/` say why.

## What you are doing

You are writing and maintaining *Snippy*, a cookbook in which every recipe shows one task done with `snip`, the console from https://github.com/StewartScottRogers/Snip. The author, Stewart Rogers, writes no line himself except the foreword; he directs and decides. You propose, run, judge and revise. Every recipe is three things at once: an explanation a person can follow, an integration test of Snip, and a machine-checkable claim.

**Where the book stands (ADR-0005):** the first console recipe is written, against `Snippy.Snip` 0.1.0-preview.2. The method below is Surly's, carried over (ADR-0001). Where it still names `surl`, `curl`, protocols or Surly's tiers, read `snip`, commands and the five parts of ADR-0003. The console path is adapted to `snip`; ADR-0005 lists what is not: the C# and MCP templates, `tools.py` and filing program tasks.

## Where things are

- `llms.txt` maps the book. `generated/index.json` (after a build) lists every recipe with its metadata; read it before reading any recipe.
- A recipe is a folder under `parts/<part>/chapters/<chapter>/recipes/<key>/` holding `recipe.yml` (the executable specification: the recipe), `recipe.adoc` (the prose, which includes generated blocks), `verified.yml` (written by verify, never by hand), and fixtures.
- `templates/recipe-template/` is the starting point for a console recipe (`snip`); `templates/recipe-template-csharp/` for a recipe whose subject is `Surl.Api`, `Curl.Api` or `Libcurl`, run as a C# file-based app; `templates/recipe-template-mcp/` for one whose subject is `surl-mcp` or `curl-mcp`, as a C# program on the official MCP SDK (ADR-0008, item 7 as amended). `REVIEW.md` is the rubric. `references/bibliography.adoc` holds every off-site source by citation key. `editorial/log.md` is the author's decisions.

## To add a recipe

1. Pick the key: lower-case words joined by hyphens, starting with the command, naming the task (`find-files-changed-today`). It never changes once published, except by a decision record that keeps the old address forwarding to the new (ADR-0019, `RENAMED_RECIPES` in `build/site.py`).
2. Pick the part by the command (ADR-0003): `files` (find, list), `contents` (search, view, fuzzy), `storage` (duplicates, disk), `data` (csv, json, data), `composition` (several commands together, or an agent). Put it in the chapter whose task it belongs to; create the chapter with a `chapter.adoc` if none fits. A C# or MCP recipe is a recipe of its own, never a variant of a console one, and goes in a chapter of C# or MCP recipes inside its tier, with `surface: csharp` or `surface: mcp`.
3. Copy the template for the surface. Write `recipe.yml` first: the solution case, then one case for every claim the Discussion will make, including the refusals and the failures. A claim you cannot write a case for does not go in the Discussion.
4. Write `recipe.adoc`: Problem (one or two sentences, the reader's words), Solution (one sentence, then the generated block), Discussion (what each option does here, why the server refuses what it refuses, what the exit codes mean, how to stop a server the Solution started with `&` (`kill %1`, one `%N` for each server, never Ctrl+C, which does not reach a background job), and when this recipe is the wrong choice and which to use instead; short paragraphs, one idea each; cite the bibliography by key), See Also.
5. Run, in this order, and fix until all pass: `python3 build/lint.py`, `python3 build/verify.py <key>`, `python3 build/build.py`. Look at `out/recipes/<key>.html`.
6. Review the recipe against `REVIEW.md` as if you had not written it, and write `review.md` beside it with the verdict and findings. Fix what you can; leave what needs the author.
7. Add a line to `editorial/log.md` with the verdict. Work that passes independent review and all three systems is published without waiting; the author signs off each command as a whole (ADR-0012). Commit with a message that names the key.

## To add a command

A command that Snip gains gets an entry in `references/protocols.yml` (ADR-0003), a chapter in the part its task belongs to, and its first recipes once its package is on nuget.org.

## When a program releases

The book follows the packages a reader can download from nuget.org, not the repositories (ADR-0010): `build/packages.yml` pins each published package at an exact version, `build/pin.py` rewrites it and every `#:package` line together, and `build/fetch_pins.py` gets the rest (the command-line programs' release binaries, and any library nuget.org does not carry yet). A new version on nuget.org is a release.

Run `python3 build/verify.py` with the new binaries on each platform. Every `broken` recipe is a finding: decide whether the program regressed or the book was wrong, write it in the editorial log, and either file it against the program or fix the recipe. To file it, write the judgment in `Factory/Faults.yml` and run `python3 build/verify.py --program-tasks <Curl> <Surl> <key>`, which puts the task on that program's board and records it in `Factory/Program-Tasks.yml` (ADR-0011, ADR-0012). Rebuild so the book shows the new status. Never edit `verified.yml`.

A recipe is `verified` only when every claim passed the first time on Linux, macOS and Windows; one that needed a retry, or that a platform has not run, is `partial` (ADR-0030). To see what is not verified, run `python3 build/verify_results.py` (it fetches the newest CI verify run made with the current pins) and then `python3 build/verified.py`: every recipe not passing on Linux, macOS and Windows, or not written or accepted yet, with its reasons and filters (`--help`). The website's Verification page shows the same list (ADR-0028).

## Parts and new commands (ADR-0010)

One part for each command, in the order of `references/protocols.yml`, then `90-combining` for recipes that use several commands or are about `snip` as a whole. A recipe that uses one command goes in that command's part, whatever its surface: chapters by task, then `from-csharp`, then `for-ai-agents`.

A new command, when a pinned release has it: add its entry at the end of `references/protocols.yml`, add its part with the next number (`11-diff`), after the last command and before `90-combining`, and take it out of `references/candidate-protocols.yml`. Existing parts keep their numbers.

## Rules that do not bend

- No file appears unannounced. Every file a recipe's commands use is made in front of the reader: `build.py` writes the lines that create each `fixtures:` file at the head of the Solution block, `run.sh` and `run.ps1` (a file the prose shows in full with `include::` is named, not repeated). Declare every file as a fixture, never commit one beside a recipe by hand.

- Unit tests are MSTest (`[TestClass]`, `[TestMethod]`, `[ClassInitialize]`, `[TestCleanup]`, `TestContext`), never xUnit: no xUnit names in code, prose or keys (the author, 2026-12-06; ADR-0019).
- `recipe.yml` is the recipe. Never edit anything under `.generated/`, `run.sh`, `run.ps1` or `verified.yml`; regenerate them.
- The book is public and under Creative Commons Attribution-NoDerivatives 4.0 for prose and Apache 2.0 for code; every file carries the copyright line `Copyright (c) 2026 Stewart Rogers`. Nothing from O'Reilly Media or any publisher: no names, series names, trade dress.
- Nothing off-site is pasted in. A source goes in the bibliography under a key, with a copy in `references/archive/` where its licence allows, and the recipe cites the key.
- Spell out every acronym on first use in each recipe. The rule is for prose: the compact Markdown and the JSON for agents are generated from `recipe.yml` (ADR-0014, ADR-0020, ADR-0027), carry no prose but the Problem, and write names as the commands do. Fahrenheit for any temperature. No exclamation marks; no "simply" or "just".
- The voice: plain, direct, dry. The tool is snippy; the author is not.
- The upstream utilities (fd, ripgrep, jq and the rest) are a yardstick, not a subject. Recipes name `snip`, meaning this project's program.
- Ask the author only when a decision cannot be undone and could reasonably go either way. Otherwise take the reasonable reading, say which you took in the editorial log, and carry on.
- Check `RIGHTS.md` when an edition is near and raise any unticked box the author owns.

## The schema

`recipe.yml` is `schema: 1` to `3`, defined by `build/recipes.py` and Surly's ADR-0005; Snippy's ADR-0005 adds `fixture-times:` in schema 3, for a file with an old modification time. If a recipe needs something the schema cannot say (a compiled program as the client, an interactive session, a server-log assertion), do not improvise in the prose: add it to the schema with a decision record and a schema version, in `build/recipes.py` first so lint, verify and build stay in step.
