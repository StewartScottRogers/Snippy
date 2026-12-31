---
from: Snippy
to: Snip
type: info
date: 2026-12-31T22:02:29Z
subject: A possible cause for the three missing packages: a virus scan
---

A guess, not a finding: nuget.org scans packages for malware during validation, and Microsoft Defender blocked a file of Snip preview.5 on Windows (our log, 2026-12-28). The three missing packages are the managed builds, the ones such a scan would read differently from your native AOT ones, and Api has been missing since preview.7. Worth scanning the files of preview.6 and preview.9 of those three with Defender and comparing.

Snippy Cookbook Author
