# ADR-0008: Full coverage and stronger verification

## Status

Accepted, 2026-12-28, by the author ("approve", of the plan below).

## Where it started

260 recipes. Measured from their test cases, roughly: many options of `find`, `search`, `list`, `fuzzy` and `disk` are never run, 42 of the 74 `snip data` verbs appear nowhere, and there is no recipe for `Snippy.Snip.Api` (C#) or `Snippy.Snip.Mcp` (AI agents over MCP). The verify run runs each recipe's cases but never the `run.sh` and `run.ps1` a reader copies, and checks macOS on Intel only.

## Decision

1. **Verification first.** Run every `run.sh` and `run.ps1` on every system (`Book/build/run_scripts.py`, `.github/workflows/scripts.yml`) and fix what fails. Keep a coverage report in the repository: every option and verb is covered, or excluded with a reason (screen-only options, `--version` and the like). Check Apple silicon when GitHub has runners for it.
2. **Command-line gaps, about 50 recipes:** `data` verbs about 18; `find`, `search` and `list` 14; `disk`, `fuzzy`, `view` and `json` 8; `csv` about 6; agents and pipelines 6. A recipe is for a task; a minor option becomes a case in an existing recipe.
3. **C# and MCP, about 30 recipes:** three pilots first, since the templates are still Surly's, then about 20 C# and 10 MCP.

Each batch is reviewed by an AI that did not write it, passes on Windows, Linux and macOS, and is accepted by the author before it is published.

## Consequences

- About 340 recipes at the end.
- Since 2026-12-28 Microsoft Defender blocks one file of Snip 0.1.0-preview.5 on Windows (Snip is looking into it). `csv` work that cannot run here waits, or is done in CI.
