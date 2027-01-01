# A Solution for some systems only says so where it says "Verified"
key: factory-label-a-platform-limited-solution
kind: factory
depends: []
status: done
## Why
find-delete-the-files-found and find-rename-files-in-bulk have Solutions for Linux and macOS only. Their other
cases run on Windows, so the page says the recipe is verified on Windows beneath a Solution that never ran there.
## Acceptance
- [x] A rendered Solution with `platforms:` names the systems it is for, beside its result
- [x] No check is loosened
## Log
- 2027-01-01 Snippy Cookbook Author: filed from the independent review.
- 2027-01-01 Snippy Factory Mechanic: build.py names the systems under the Solution; no check changed. Done by the Cookbook Author inline.
