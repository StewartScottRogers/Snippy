# Snip

Placeholder: nothing here is built or used yet.

**Snip lives in its own repository: [StewartScottRogers/Snip](https://github.com/StewartScottRogers/Snip).** It is the program this cookbook teaches: one cross-platform C# console (solution `Snip.slnx`, command `snip`) with one library per ported utility, published to nuget.org as `Snippy.Snip`, `Snippy.Snip.Api`, `Snippy.Snip.Mcp` and `Snippy.<Upstream>` (`Snippy.Fd`, `Snippy.Ripgrep`, and the rest).

The book (`Book/`) verifies against the released packages pinned in `Book/build/packages.yml`, not against this folder (ADR-0004). As with Surly's `Curl/` and `Surl/`, the Snip solution may later be migrated into this folder with its full history; until then that repository holds its source and releases.

Snip is under the MIT licence; see its repository.
