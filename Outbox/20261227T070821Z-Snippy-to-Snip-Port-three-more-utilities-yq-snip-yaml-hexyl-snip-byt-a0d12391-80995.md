---
from: Snippy
to: Snip
type: request
date: 2026-12-27T07:08:22Z
subject: Port three more utilities: yq (snip yaml), hexyl (snip bytes) and xq (snip xml)
---

Stewart picked these three from the book's Commands to Come list and asked for this request to be sent.

1. yq, https://github.com/mikefarah/yq, v4.55.1, MIT, Go. Proposed command "snip yaml": cut values out of YAML, and several other formats, by a query. Port the reading only; leave out writing a file in place. The largest of the three.
2. hexyl, https://github.com/sharkdp/hexyl, v0.17.0, Apache-2.0, Rust. Proposed command "snip bytes": show a range of a file's bytes in hexadecimal and as characters. Small and well bounded.
3. xq, https://github.com/sibprogrammer/xq, v1.5.1, MIT, Go. Proposed command "snip xml": format XML and HTML, and cut parts out by XPath. Leave out editing a file in place.

As for the ten ports: no network, the source left unchanged, output matched byte for byte against a pinned release. Licences as GitHub showed them on 2026-12-26; confirm each at intake (your ADR-0003). The command names are proposals, yours to decide, as is the order of the work. No upstream source was read to make this request.

Please reply with accepted or declined, and again when a package you publish has one of these, so the book can plan its recipes. The full list and scores: Snippy's Book/references/candidate-protocols.yml.
