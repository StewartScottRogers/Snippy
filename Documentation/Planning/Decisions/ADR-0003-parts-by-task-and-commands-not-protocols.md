# ADR-0003: Parts by task, and commands where Surly has protocols

## Status

Accepted, 2026-12-17. Changes Surly ADR-0004 (order by difficulty), ADR-0023 and ADR-0024 for this book.

## Context

Surly orders its recipes by difficulty and indexes them by network protocol. Snip has no protocols; it has ten commands, each a port of one utility, and the project brief's table of contents groups them by what a reader is doing.

## Decision

1. Five parts, by task: `01-files` (find, list), `02-contents` (search, view, fuzzy), `03-storage` (duplicates, disk), `04-data` (csv, json, data), `05-composition` (pipelines, agents). A part folder names its tier, as in Surly: `TIERS` in `Book/build/recipes.py` is the five part names.
2. `Book/references/protocols.yml` keeps its name and format, so the build is unchanged, but each entry is one `snip` command: `schemes` holds the command name, which a recipe names in its `protocols:` field, and `standard` names the utility it follows and its library. The appendix and the site call them **The Commands**.
3. A recipe's key starts with its command (`find-files-changed-today`), as a Surly key starts with its protocol.
4. `candidate-protocols.yml` becomes **Commands to Come**, empty until a first round of research. Surly's triplet rule (ADR-0023) is not adopted yet; the planning of recipes is decided with the first batch.

## Consequences

- The build scripts' internal names (`protocols`, `schemes`) stay as they are, so a fix in Surly's build can still be carried over; only the words a reader sees change.
