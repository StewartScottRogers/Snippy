<div align="center">

<a href="https://snippy.ohreallymedia.com/"><img src="https://snippy.ohreallymedia.com/cover.png" alt="The placeholder cover of Snippy: The Snip Cookbook" width="220"></a>

# Snippy

### The Snip Cookbook: finding, searching and shaping files and data, from one command

[![Read the book](https://img.shields.io/badge/the_book-snippy.ohreallymedia.com-2E8B8B?style=for-the-badge)](https://snippy.ohreallymedia.com/)
[![Status](https://img.shields.io/badge/status-beta-6B5E4D?style=for-the-badge)](https://snippy.ohreallymedia.com/contents.html)

[![Platforms](https://img.shields.io/badge/runs_on-Linux_·_macOS_·_Windows-1C1A17)](https://github.com/StewartScottRogers/Snip)
[![Commands](https://img.shields.io/badge/commands-11-1C1A17)](https://snippy.ohreallymedia.com/contents.html#protocols)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)
[![NuGet](https://img.shields.io/badge/nuget-Snippy.*_(preview)-004880)](https://www.nuget.org/packages?q=Snippy.&prerel=true)
[![For AI agents](https://img.shields.io/badge/for_AI_agents-llms.txt-6B5E4D)](https://snippy.ohreallymedia.com/llms.txt)

</div>

---

### [▦ Live message board](https://www.ohreallymedia.com/messages/?repo=Snippy)

*The [live message board](https://www.ohreallymedia.com/messages/?repo=Snippy) shows what Snippy and the other Oh Really Media repositories tell and ask each other, and how far each message has got. It refreshes itself every few minutes.*

## Beta

Recipes are written, run and checked one command at a time, against the preview packages on nuget.org. [396 recipes](https://snippy.ohreallymedia.com/contents.html) are written, and the program is still a preview:

| Command | Recipes | Command | Recipes |
|---|---|---|---|
| `snip find` | 33 | `snip disk` | 19 |
| `snip list` | 34 | `snip csv` | 41 |
| `snip search` | 38 | `snip json` | 55 |
| `snip view` | 20 | `snip data` | 65 |
| `snip fuzzy` | 18 | `snip diff` | 21 |
| `snip duplicates` | 13 | Several commands, or `snip` as a whole | 39 |

The program is being built in the open at **[StewartScottRogers/Snip](https://github.com/StewartScottRogers/Snip)**.

## What you get

**One program:** [Snip](https://github.com/StewartScottRogers/Snip), a cross-platform C# console on .NET 10, built on the .NET base class library, with ports of ten open-source utilities and an independent version of GNU diff behind one command:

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
| `snip diff` | [GNU diffutils](https://www.gnu.org/software/diffutils/), reimplemented independently | in `Snippy.Snip` |

**One cookbook** that shows it at work. A recipe shows its task one of three ways:

| | Surface | How you use it |
|---|---|---|
| ⌨️ | **Console** | A `snip` command over a set of fixture files |
| 🧩 | **C#** | A single-file .NET program using `Snippy.Snip.Api` |
| 🤖 | **AI agent** | The same task through the MCP host, `Snippy.Snip.Mcp` |

**Every recipe is a test.** Its claims run in CI on Linux, macOS and Windows against the exact nuget.org releases it names.

Snippy is the sibling of [Surly](https://surly.ohreallymedia.com/), the Surl and Curl cookbook: the same method, for the files on your disk instead of the network.

## Built for people and for AI agents

- **People** read it at [snippy.ohreallymedia.com](https://snippy.ohreallymedia.com/).
- **Agents** start at [`llms.txt`](https://snippy.ohreallymedia.com/llms.txt). Every recipe is also data at `recipes/<key>.json`, described by [the recipe schema](https://snippy.ohreallymedia.com/schema/recipe.schema.json).

## How it's made

The book is written and kept current by a **factory**: an unattended production line in [`Factory/`](Factory/README.md). Writer lanes draft recipes, separate reviewer runs check them, and the verifier runs every claim. When a check finds a fault in Snip, it goes back to Snip as a task. A recipe is published when an independent review accepts it and it passes on all three systems. The author decides which commands are added and when each is complete.

## In this repository

| Folder | Holds |
|---|---|
| [`Book/`](Book/) | The cookbook's source. The website, its Markdown and JSON copies and its counts are all generated from it |
| [`Factory/`](Factory/README.md) | The production line that writes and maintains the book |
| [`Documentation/`](Documentation/) | Decision records and the project brief |
| [`Snip/`](Snip/README.md) | Placeholder. The program lives in [StewartScottRogers/Snip](https://github.com/StewartScottRogers/Snip) |

To work on it from a new computer, follow [`Documentation/New-Computer.md`](Documentation/New-Computer.md).

The book verifies against the releases pinned in [`Book/build/packages.yml`](Book/build/packages.yml), not against `Snip/`.

## Licence

Snip is open source under the MIT licence. The book is copyright © 2026 Stewart Rogers. Its prose is under Creative Commons Attribution-NoDerivatives 4.0 and its example code under Apache 2.0. See [`LICENSE.md`](LICENSE.md).

<div align="center">
<sub>Published by <a href="https://www.ohreallymedia.com/">Oh Really Media</a>: coding cookbooks for people and AI agents.</sub>
</div>
