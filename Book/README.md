# Snippy - the cookbook

Copyright © 2026 Stewart Rogers. The prose is under Creative Commons Attribution-NoDerivatives 4.0 (read it, share it unchanged, learn from it, credit the author); the example code is under Apache 2.0 (use it, port it, keep the notice). See `LICENSE.txt`, `LICENSE-CODE.txt` and `RIGHTS.md`. The program the recipes run, Snip, is open source under the MIT licence at https://github.com/StewartScottRogers/Snip.

Published under the **Oh Really Media** imprint. The title, subtitle, author and imprint are set in `book.yml` and nowhere else (Surly's ADR-0002, carried over).

A cookbook in the Problem / Solution / Discussion form. Every recipe will show one task done with `snip`: as a command, as a C# program, or as an AI agent. 186 console recipes are written (ADR-0005); every chapter under `parts/` without one is planned.

| Where | What |
|---|---|
| `AI.md` | Read first: how the book is written and maintained |
| `book.adoc` | The spine; includes the generated chapter order |
| `front-matter/` | Foreword (the author's own hand) and preface |
| `parts/<part>/chapters/<chapter>/recipes/<key>/` | One folder per recipe: `recipe.yml` (the executable specification), `recipe.adoc` (the prose), generated `run.sh` and `run.ps1`, `verified.yml`, fixtures |
| `references/` | The bibliography by citation key, the ten commands (`protocols.yml`, ADR-0003), and the API reference data |
| `templates/` | Copy a template to start a recipe (the C# and MCP templates are still Surly-shaped; ADR-0005) |
| `images/` | The chihuahua (`chihuahua.svg`), its head as the mark and site icon (`mark.svg`), the cover (`cover.svg`), and the Gource film of the source growing with its cover cuts (`snippy-history*`, made by `build/film.py`); all rights reserved |
| `site/` | The landing page template; `build/site.py` builds it into `out/site/` |
| `build/` | `lint.py`, `verify.py`, `build.py`, `site.py` and the setup steps |
| `REVIEW.md` | The rubric an AI reviewer applies to every recipe |
| `editorial/log.md` | The author's decisions, the record of human authorship |
| `llms.txt` | Where a machine starts |
| `generated/`, `out/`, `dist/` | Build output, not committed |

Build the website: `python3 build/lint.py && python3 build/build.py && python3 build/site.py`, then open `out/site/index.html`.
