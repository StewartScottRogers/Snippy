# Templates

To add a recipe: copy `recipe-template/` to `parts/<part>/chapters/<chapter>/recipes/<key>/`, rename every `KEY` to the key (the folder name), fill `recipe.yml` (one case per claim the Discussion will make; exactly one with `role: solution`), write the four sections in `recipe.adoc`, then run lint, verify and build (see `../build/README.md`). The build refuses a recipe whose `key` differs from its folder name, and lint refuses one whose Discussion claims are not cases.

| Template | For a recipe whose subject is | Cases |
| --- | --- | --- |
| `recipe-template/` | `snip` on the console | `run:`, a shell line |
| `recipe-template-csharp/` | `Snippy.Snip.Api` from .NET code | `program:`, a C# file-based app beside `recipe.yml`, run with `dotnet run` |
| `recipe-template-mcp/` | `snip-mcp`, driven by an AI agent | `program:`, a C# file-based app on the official MCP SDK that starts the server from PATH and calls its tools |

For a C# or MCP recipe: rename `program.cs` to what it does, put the recipe in a chapter of C# or MCP recipes inside its part, and run `python3 build/pin.py <package> <version>` rather than typing a version: the `VERSION` placeholders become the book's pins. An MCP program names each tool literally in `CallToolAsync("...")`, which is how lint finds it. The build writes `mcp.json`, a client configuration, beside `run.sh` and `run.ps1`.
