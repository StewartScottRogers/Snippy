<div align="center">

<a href="https://snippy.ohreallymedia.com/"><img src="https://snippy.ohreallymedia.com/cover.png" alt="The placeholder cover of Snippy: The Snip Cookbook" width="220"></a>

# Snippy

### The Snip Cookbook: finding, searching and shaping files and data, from one command

[![Read the book](https://img.shields.io/badge/the_book-snippy.ohreallymedia.com-2E8B8B?style=for-the-badge)](https://snippy.ohreallymedia.com/)
[![Status](https://img.shields.io/badge/status-in_the_works-6B5E4D?style=for-the-badge)](https://snippy.ohreallymedia.com/contents.html)

[![Platforms](https://img.shields.io/badge/runs_on-Linux_·_macOS_·_Windows-1C1A17)](https://github.com/StewartScottRogers/Snip)
[![Commands](https://img.shields.io/badge/commands-10_planned-1C1A17)](https://snippy.ohreallymedia.com/contents.html#protocols)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)
[![NuGet](https://img.shields.io/badge/nuget-Snippy.*_(preview)-004880)](https://www.nuget.org/packages?q=Snippy.&prerel=true)
[![For AI agents](https://img.shields.io/badge/for_AI_agents-llms.txt-6B5E4D)](https://snippy.ohreallymedia.com/llms.txt)

</div>

---

### [▦ Live message board](https://www.ohreallymedia.com/messages/?repo=Snippy)

*The [live message board](https://www.ohreallymedia.com/messages/?repo=Snippy) shows what Snippy and the other Oh Really Media repositories tell and ask each other, and how far each message has got. It refreshes itself every few minutes.*

## In the works

Recipes are written, run and checked one command at a time, against the preview packages on nuget.org. Written so far:

- [Finding files changed in the last 24 hours](Book/parts/01-files/chapters/01-find/recipes/find-files-changed-in-the-last-24-hours/recipe.adoc), with `snip find`
- [Finding identical files under a folder](Book/parts/03-storage/chapters/01-duplicates/recipes/duplicates-find-identical-files-under-a-folder/recipe.adoc), with `snip duplicates`
- [Getting one field from matching JSON records](Book/parts/04-data/chapters/02-json/recipes/json-get-one-field-from-matching-records/recipe.adoc), with `snip json`
- [Keeping some columns of a CSV file](Book/parts/04-data/chapters/01-csv/recipes/csv-keep-some-columns-of-a-file/recipe.adoc), with `snip csv`

Every other chapter is planned.

The program is being built in the open at **[StewartScottRogers/Snip](https://github.com/StewartScottRogers/Snip)**.

## What you will get

**One program:** [Snip](https://github.com/StewartScottRogers/Snip), a cross-platform C# console on .NET 10, built on the .NET base class library, with ports of ten open-source utilities behind one command:

| Command | Follows | Package |
|---|---|---|
| `snip find` | [fd](https://github.com/sharkdp/fd) | `Snippy.Fd` |
| `snip list` | [eza](https://github.com/eza-community/eza) | `Snippy.Eza` |
| `snip search` | [ripgrep](https://github.com/BurntSushi/ripgrep) | `Snippy.Ripgrep` |
| `snip view` | [bat](https://github.com/sharkdp/bat) | `Snippy.Bat` |
| `snip fuzzy` | [fzf](https://github.com/junegunn/fzf) | `Snippy.Fzf` |
| `snip duplicates` | [duff](https://github.com/elmindreda/duff) | `Snippy.Duff` |
| `snip disk` | [gdu](https://github.com/dundee/gdu) | `Snippy.Gdu` |
| `snip csv` | [csvkit](https://github.com/wireservice/csvkit) | `Snippy.Csvkit` |
| `snip json` | [jq](https://github.com/jqlang/jq) | `Snippy.Jq` |
| `snip data` | [Miller](https://github.com/johnkerl/miller) | `Snippy.Miller` |

**One cookbook** that shows it at work. Each recipe will come three ways:

| | Surface | How you use it |
|---|---|---|
| ⌨️ | **Console** | A `snip` command over a set of fixture files |
| 🧩 | **C#** | A single-file .NET program using `Snippy.Snip.Api` |
| 🤖 | **AI agent** | The same task through the MCP host, `Snippy.Snip.Mcp` |

**Every recipe is a test.** Its claims will run in CI on Linux, macOS and Windows against the exact nuget.org releases it names.

Snippy is the sibling of [Surly](https://surly.ohreallymedia.com/), the Surl and Curl cookbook: the same method, for the files on your disk instead of the network.

## Built for people and for AI agents

- **People** will read it at [snippy.ohreallymedia.com](https://snippy.ohreallymedia.com/).
- **Agents** start at [`llms.txt`](https://snippy.ohreallymedia.com/llms.txt). Every recipe will also be data at `recipes/<key>.json`, described by [the recipe schema](https://snippy.ohreallymedia.com/schema/recipe.schema.json).

## How it's made

The book is written and kept current by a **factory**: an unattended production line in [`Factory/`](Factory/README.md). Writer lanes draft recipes, separate reviewer runs check them, and the verifier runs every claim. When a check finds a fault in Snip, it goes back to Snip as a task. The author accepts every recipe before it counts as published.

## In this repository

| Folder | Holds |
|---|---|
| [`Book/`](Book/) | The cookbook's source. The website, its Markdown and JSON copies and its counts are all generated from it |
| [`Factory/`](Factory/README.md) | The production line that writes and maintains the book |
| [`Documentation/`](Documentation/) | Decision records and the project brief |
| [`Snip/`](Snip/README.md) | Placeholder. The program lives in [StewartScottRogers/Snip](https://github.com/StewartScottRogers/Snip) |

To work on it from a new computer, follow [`Documentation/New-Computer.md`](Documentation/New-Computer.md).

The book will verify against the releases pinned in [`Book/build/packages.yml`](Book/build/packages.yml), not against `Snip/`.

## Licence

Snip is open source under the MIT licence. The book is copyright © 2026 Stewart Rogers. Its prose is under Creative Commons Attribution-NoDerivatives 4.0 and its example code under Apache 2.0. See [`LICENSE.md`](LICENSE.md).

<div align="center">
<sub>Published by <a href="https://www.ohreallymedia.com/">Oh Really Media</a>: coding cookbooks for people and AI agents.</sub>
</div>
