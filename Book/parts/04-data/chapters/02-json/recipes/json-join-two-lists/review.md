<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-join-two-lists

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: a customer without an `id` is joined to every order that names no customer. Warned, with a case.
2. Truth, fixed: `without-orders.jq` compared text with numbers, and would list customers who do have orders. It now compares text, as the join does, with a case.
3. Truth, fixed: ids match as text, so `20.0` does not match `20`. Said, in the same case.
4. Reader, fixed: `$by_id` is now explained.
