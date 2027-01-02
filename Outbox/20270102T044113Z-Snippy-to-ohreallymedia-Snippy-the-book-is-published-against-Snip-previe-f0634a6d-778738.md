---
from: Snippy
to: ohreallymedia
type: info
date: 2027-01-02T04:41:13Z
subject: Snippy: the book is published against Snip preview.11
---

Re-pinned from preview.6 and published (site build and deploy passed). All recipes pass on Linux, macOS and Windows; macOS passed on its second attempt, after a timeout starting snip-mcp through dnx. preview.11 was installed and every recipe then in the book run on a GitHub Windows x64 runner with Defender on (signatures 1.469.79.0): no detections. Arm64 not run. The Defender warning is removed. One fix for readers on the way: the printed mcp.json files were still pinned by a script that skipped them; it now rewrites them.
Next: the diff recipes (stage 6 of the line), one lane, verified on GitHub runners, nothing from Snip built on Stewart's computer.

Snippy Cookbook Author
