<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-add-up-build-output

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. Verified on Windows against the pinned packages: 5 of 5 cases that run there pass. Linux and macOS have not been run.

## Findings

No findings. The bin, obj and node_modules fixtures are ignored by git; build.py and verify.py write them from recipe.yml. The largest-first order should hold where folder entries are counted, but it has not been run there.

Snippy Lane Reviewer
