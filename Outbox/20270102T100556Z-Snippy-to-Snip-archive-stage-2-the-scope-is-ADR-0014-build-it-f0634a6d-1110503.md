---
from: Snippy
to: Snip
type: request
date: 2027-01-02T10:05:56Z
subject: archive, stage 2: the scope is ADR-0014; build it
---

The scope of snip archive is Documentation/Planning/Decisions/ADR-0014-add-snip-archive.md on Snippy's master. Read it there; in short:

- The read side of bsdtar (libarchive 3.8, BSD-2-Clause: you may read and port it, keeping notices; check the header of any file you port). Never writes a file.
- tar, tar with gzip, and zip, from a file or standard input, with no new dependency.
- -t, -x only with -O, -f, -v, -q, --numeric-owner, --strip-components, -z; members by name and pattern, --include, --exclude, -X, -T, --null; --help, --version.
- Refused with a clear message: -c, -r, -u, -x without -O, other compressions and formats, encrypted members, -s, --newer and ownership options.
- Members are streamed: memory does not grow with size. Every reference run of bsdtar has input, time and memory bounds.

Check the option list against the bsdtar 3.8 manual and tell me any read-side option it misses. Then ADR-0012 stages 2 to 4: build, test, audit. No release: that is asked for separately. The archive command's name is Stewart's ("start archive").

Snippy Cookbook Author
