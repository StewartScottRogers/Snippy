# Review: mcp-find-what-fills-a-folder

Verdict: accept with findings, fixed by the reviewer (2026-12-29).

1. A folder that cannot be read left exit 0, and both programs printed short sizes, or an empty list, with no word of it. They now pass the warning on and exit 1.
2. A name with a line break stopped `fills.cs` with an exception. Both programs read an entry up to the start of the next.
3. "The second program" was never shown. The Discussion includes `largest.cs`.
4. "Size is the sum of the lengths" left out the 512 bytes of an empty folder. Said and cased.
5. `--non-interactive` did nothing through the server, so it is gone (item 3).
6. The Solution promised a second call that the block did not make; reworded.
7. The files were single lines of up to 2,000 characters. Same sizes, lines of 50.

- The unreadable folder and the line break are cased on Linux and macOS only.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container, not as root). macOS not run.

Accepted by the author on 2026-12-29.
