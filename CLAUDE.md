# Snippy

Monorepo for *Snippy: The Snip Cookbook*, the sibling of Surly. `Book/` and `Factory/` are active; `Snip/` is a placeholder: the program lives in https://github.com/StewartScottRogers/Snip.

- Status: the first recipe is written, against the preview packages on nuget.org (ADR-0005). Every other chapter is planned.
- Working on the book: read `Book/AI.md` first. It is the whole method.
- Running or working as the factory: `Factory/README.md` and `Factory/Policy/`.
- Decisions and their reasons: `Documentation/Planning/Decisions/README.md`. Surly's decisions are inherited in `Decisions/Surly/` (ADR-0001).
- What still speaks of surl and curl and is not adapted yet: the end of ADR-0005.
- The project brief and technical requirements: `Documentation/Planning/Briefs/`.
- Names: "Snip" for software, code and commands; "Snippy" for the book, the site and the package prefix (`Snippy.Snip`, `Snippy.Fd`, ...).
- Portability: any computer may be retired without notice, and a fresh clone on another must be enough to carry on. Keep rules, decisions, handoffs and tooling in this repository, never only in an assistant's local memory or a machine's settings. Do not depend on one machine's paths, drives or environment variables; script or document every prerequisite. Push work before stopping. Never commit secrets: document which are needed and where to get them.
- Setting up a new computer, or retiring one: `Documentation/New-Computer.md`; `sh check-computer.sh` lists what is missing.
- Licensing is per folder: `LICENSE.md`.
- Commits end with the attribution lines the session provides; the author's name is Stewart Rogers.
