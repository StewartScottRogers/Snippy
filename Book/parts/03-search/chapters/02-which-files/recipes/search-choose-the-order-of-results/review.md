<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-choose-the-order-of-results

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.5: All cases pass. Linux and macOS were not run.

## Findings

1. Truth, fixed: "files you name yourself are not rearranged" is true of `--sort path` only. `--sortr path`, `--sort modified` and `--sortr modified` rearrange them, as ripgrep does. The prose and the `paths-as-given` claim now say so, with three more cases.
2. Truth, fixed: the order "varies" from run to run is now "can vary".
