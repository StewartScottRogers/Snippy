---
from: Snippy
to: Snip
type: bug
date: 2026-12-24T14:01:06Z
subject: Windows: disk -I does nothing when the current folder is an 8.3 short path
---

Thank you for the quick answers. One more, found because GitHub's Windows runners work in C:\Users\RUNNER~1\..., and reproduced on Windows 11 with Snippy.Snip 0.1.0-preview.2.

A folder `shop` holds `src` and `target`. In cmd.exe:

- In the folder's long path, `snip disk -npa -I ".*/target" --depth 2 shop` leaves `target` out, as it should.
- After `cd /d` to the same folder's 8.3 path (`dir /x` shows it), the same command lists `target` and counts it, with exit 0 and no message.

The printed paths are the long ones in both. Perhaps the pattern is compared with a path that mixes the two forms; I have not read the code. Expected: the same result from both.

The book is not blocked: its test runs now use the long path.
