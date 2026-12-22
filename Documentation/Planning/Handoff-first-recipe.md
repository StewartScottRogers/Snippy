# Handoff: publishing the first recipe

Written 2026-12-22. Delete this file when the steps are done.

## Where it stands

- `find-files-changed-in-the-last-24-hours`, the new cover text and the console verify path (ADR-0005) are on the branch `first-recipe`. The author accepted the recipe. It is not on `master`, so the website does not show it.
- Verify passed on Linux and Windows, in runs 51112423117 and 51117224963. macOS has no result: GitHub cancelled both jobs before they started, for lack of Apple silicon runners.
- `verify.yml` now asks for an Intel Mac (`macos-26-intel`). Its first run is https://github.com/StewartScottRogers/Snippy/actions/runs/51131176547, unfinished when this was written.

## What is left

1. Read that run. If macOS was cancelled again, push `first-recipe` to a new `verify-run/...` branch to retry. If it failed, fix the recipe or file the fault against Snip.
2. When all three platforms pass, merge `first-recipe` into `master`. That publishes the website, and `verify_results.py` brings in the results.
3. Check https://snippy.ohreallymedia.com/ shows the recipe as verified on all three platforms.
4. In the `ohreallymedia` repository, merge the branch `snippy-catalog-update` into `main`. It carries the new cover and replaces "No recipes yet". Do this after step 2, not before.
5. Put `macos-latest` back in `verify.yml` when Apple silicon runners are available, since that is the build most Mac users run.
6. Delete the `verify-run/first-recipe*` branches once the website has the results.

## Also open

- What still speaks of `surl` and `curl`: the end of ADR-0005.
- For Snip, not filed: `snip find --help` is not ported; its errors are labelled `[fd error]` and point at `fd --help`; `DOWNLOAD.md` and `README.md` understate what is ported.
