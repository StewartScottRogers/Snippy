# ADR-0004: `Snip/` is a placeholder; verify is adapted with the first recipe

## Status

Accepted, 2026-12-17.

## Context

Surly keeps `Curl/` and `Surl/` as placeholders for the two programs, which live in their own repositories until they migrate. Snip lives in https://github.com/StewartScottRogers/Snip. Surly's verification scripts start `surl` and `curl`, fetch their releases, and file program tasks on their boards; none of that is meaningful until Snip has a release and the book has a recipe.

## Decision

1. `Snip/` is a placeholder project that builds nothing, with a README pointing at the Snip repository. The book verifies against the released `Snippy.*` packages pinned in `Book/build/packages.yml`, never against this folder (Surly ADR-0010).
2. These scripts are carried over from Surly as they are and still speak of `surl` and `curl`. They are adapted to `snip` as part of the first vertical slice (one command, one recipe, verified), not before, so their shape follows a real recipe: `build/verify.py`, `build/fetch_pins.py`, `build/program_tasks.py`, `build/probe.py`, `build/tools.py`, `build/mcp.py`, the `surl-options`/`curl-options` fields of `recipe.yml`, the recipe templates, `.github/workflows/verify.yml`, `Factory/factory.yml`'s boards, and and `Factory/tests/` (its tests copy the Curl and Surl boards and read Surly's own tasks and recipes, so they fail here until they are rewritten against Snippy's first task and recipe).
3. The site's build (`lint.py`, `build.py`, `site.py`, `machine.py`, `agent.py`, `api_reference.py`) is already adapted and runs with zero recipes.

## Consequences

- The website can be published now; the verify path is knowingly incomplete and listed here, so nobody mistakes it for working.
- The first recipe's task includes this list as its acceptance criteria.
