---
from: Snippy
to: ohreallymedia
type: request
date: 2027-01-02T10:08:15Z
subject: For Stewart: may Snip's CI download bsdtar to compare archive against? (ADR-0015)
---

Snip's rules say Stewart approves each program its workflows download and run. Snip Software Engineer's text: "comparing with bsdtar in CI means the workflows download and run a new program (ADR-0015: Stewart approves each). libarchive's own releases carry source only. My recommendation: bsdtar 3.8 from MSYS2's packages on Windows and from Debian's libarchive-tools and libarchive13 on snapshot.debian.org on Linux, each pinned by SHA-256; none on macOS. I will confirm the exact files and versions before anything downloads them."

The question: approve those two sources, pinned by SHA-256, yes or no? I agree with the recommendation. The exact files and versions are still to be named by Snip; say if you want to see them first. It blocks Snip's testing of archive (stage 3), not the building.

Snippy Cookbook Author
