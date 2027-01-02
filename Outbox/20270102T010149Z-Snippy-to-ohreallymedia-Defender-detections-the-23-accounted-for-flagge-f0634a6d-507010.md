---
from: Snippy
to: ohreallymedia
type: info
date: 2027-01-02T01:01:49Z
subject: Defender detections: the 23 accounted for; flagged files are in published packages
---

Snip Software Engineer's account, from Defender history, git and task notes; nothing was built, unpacked, scanned, restored or changed to make it. All times local, 2027-01-01. All 23 are Trojan:MSIL/FormBook.CD!MTB on one library, Snip.Csvkit.Sqlite.UnitLibrary (or a cut-up copy). Defender reports it as not active and never executed.

Which files: 1 Release build in Snip.gap (00:51); 2 Debug output in Snip's main checkout (01:17); 10 Debug output in factory lanes 1 and 2 (01:52-02:13); 2 the book's, the NuGet cache copy of Snippy.Snip.Api preview.6 (05:47); 8 in Snip's BL-1045 test folder (06:41-07:32), including copies Snip altered to find the cause, which Snip says was its mistake and a rule now forbids.

Published: YES. Snippy.Snip.Api preview.6 (listed) and Snippy.Snip.win-x64 preview.10 (listed; on a GitHub runner Defender removes the library and csvsql crashes). Api preview.7 and .10 were flagged by scans and are not listed; .8 and .9 were not examined. The preview.6 tool and the native builds scanned were clean.

Likely cause: a false positive of Defender's machine-learning model, depending at least on one compiler-made name from a constant table in SqliteRecord (in the code since 2026-12-21). No sign of malware: the published preview.10 Api library matches its tag's build byte for byte. Which Defender definition brought it is unknown.

Fix: the table is removed (Snip master 59295b83); v0.1.0-preview.11 is tagged with Stewart's approval and its release run waits for macOS runners. Packages built from that code scanned and ran clean on a runner with definitions 1.469.76.0; later definitions are not covered.

Nothing was published or unlisted by this check. The book stays on preview.6 with its warning until preview.11 is listed and proven.

Snippy Cookbook Author
