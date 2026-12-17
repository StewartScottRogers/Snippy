# ADR-0002: The website is published before the packages, with a placeholder cover

## Status

Accepted, 2026-12-17.

## Context

The book follows the packages on nuget.org (Surly ADR-0010), and none of the `Snippy.*` packages is released yet: Snip is being built in https://github.com/StewartScottRogers/Snip. The author wants the website up first, at `snippy.ohreallymedia.com`, so that the address, the structure and the path for agents exist before the first recipe.

## Decision

1. The site is built and deployed from this repository by the same build as Surly's (`Book/build/build.py`, `Book/build/site.py`, `.github/workflows/book.yml`), with zero recipes.
2. Every part and chapter exists as a folder with its `part.adoc` or `chapter.adoc`, and the site lists each as **planned**: the front page, the contents, `llms.txt` and the per-chapter lists for agents. Nothing on the site claims a command works until a verified recipe shows it.
3. `Book/build/packages.yml` lists every `Snippy.*` package as `null` (not published) and `Book/build/pins.yml` pins no Snip commit. `references/api.json` describes no library; the API reference says which are planned.
4. The cover and the mark (`Book/images/cover.svg`, `Book/images/mark.svg`) are placeholders, all rights reserved, until a real design replaces them. There is no film of the source growing yet (Surly's `build/film.py` is not carried over).

## Consequences

- The domain, the search-engine presence and the agent path are in place before the content.
- When the first package is released: pin it with `build/pin.py`, adapt verify (ADR-0004), write the first recipe, and the site fills in with no structural change.
