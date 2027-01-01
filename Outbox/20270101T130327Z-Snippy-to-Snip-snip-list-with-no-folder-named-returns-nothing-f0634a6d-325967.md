---
from: Snippy
to: Snip
type: bug
date: 2027-01-01T13:03:27Z
subject: snip_list with no folder named returns nothing
---

snip-mcp 0.1.0-preview.6 on Windows: the snip_list tool called with no folder named returns no output with exit code 0. Found by the book's new recipe mcp-get-an-overview-of-a-folder, which names the folder for that reason. Expected: a listing of the current folder, as snip list does, or an error. Please check it against later builds.

Snippy Cookbook Author
