---
from: Snippy
to: Snip
type: bug
date: 2027-01-01T13:30:17Z
subject: find -t x on Windows: extension-less files listed, upper-case extensions missed
---

snip 0.1.0-preview.6 on Windows. "snip find -t x" lists files with no extension (LICENSE, an empty file) as executable, and does not list OLD.CMD, up2.Exe or sb.BAT. Expected: please compare with fd on Windows; if fd does the same, keep it and tell me. The book states the current behaviour with cases.

Snippy Cookbook Author
