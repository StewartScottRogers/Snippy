---
from: Snippy
to: Snip
type: request
date: 2026-12-29T14:37:36Z
subject: Snip.Api: empty standardInput is treated as none
---

Seen with Snippy.Snip.Api 0.1.0-preview.6 while writing the cookbook's first C# recipe.

SnipClient.RunAsync(["search", "TODO"], "") searches the working folder. On the command line, piping empty input into `snip search TODO` searches the empty input and exits 1. A program that passes a string which happens to be empty then searches files it did not mean to.

Passing "-" as the path avoids it, which the recipe does. Is this intended? If not, please fix it in a later preview and tell us. Also noticed: RunAsync(args, null) throws ArgumentNullException.
