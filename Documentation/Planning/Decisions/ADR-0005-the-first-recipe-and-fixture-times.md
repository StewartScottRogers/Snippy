# ADR-0005: The first recipe, the console verify path, and `fixture-times`

## Status

Accepted, 2026-12-22.

## Context

`Snippy.Snip`, `Snippy.Snip.Api` and `Snippy.Snip.Mcp` 0.1.0-preview.2 are on nuget.org, so ADR-0002's wait is over for recipes that use the console. ADR-0004 says the scripts carried over from Surly are adapted with the first recipe. That recipe, `find-files-changed-in-the-last-24-hours`, needs a file with an old modification time, which `recipe.yml` could not express.

## Decision

1. The book pins the three published packages at 0.1.0-preview.2. The ten per-utility libraries stay `null`.
2. `build/fetch_pins.py` installs `snip` as a reader does, with `dotnet tool install` at the pinned version, into a folder of its own. verify records the package version, because `snip --version` leaves out the preview suffix.
3. `recipe.yml` gains `fixture-times:` in schema 3: a map from a path under `fixtures:` to a local time, `"YYYY-MM-DD HH:MM"`. Any other fixture is as new as the run. The book and `run.sh` show it as `touch -t`; `run.ps1` sets `LastWriteTime`.
4. `surl-options` and `curl-options` become `snip-options`. The agents' record is version 2.0: `options` holds `snip`, and `fixtureTimes` is new. No recipe was published under the old version.
5. `snip` prints the platform's own path separator and `--path-separator` is not ported, so a console recipe's expected paths accept `/` and `\`.

## Consequences

- Adapted from ADR-0004's list: `verify.py`, `fetch_pins.py`, `probe.py`, `mcp.py`, the options fields, the console template and `.github/workflows/verify.yml`.
- Still Surly's, for the first C# recipe, MCP recipe and broken recipe: `recipe-template-csharp/`, `recipe-template-mcp/`, `tools.py`, `program_tasks.py` (with `verify.py --program-tasks`) and `Factory/tests/`.
- Each new Snip preview means re-pinning and running verify again.
