# Editorial log

One line per decision by the author, newest last. This is the record of human authorship (Surly's ADR-0003, carried over): what was proposed, what the author decided, and why. Only the author's own decisions go here.

| Date | Recipe or item | Decision | Author's notes |
|---|---|---|---|
| 2026-12-16 | Names: Snippy (book, domain), Snip (console, `Snip.slnx`), `Snippy.<Upstream>` (libraries) | Accepted | Mirrors Surly, Surl and Curl |
| 2026-12-17 | Repository scaffold copied from Surly, no recipes; public; placeholder cover; `Snip/` placeholder pointing at the Snip repository | Accepted | The website goes up before the packages (ADR-0002) |
| 2026-12-22 | Cover: "Recipes that run, verified against the program they describe" replaced, since it was not true yet | Accepted | "In the works: every recipe will be run before it counts" |
| 2026-12-22 | `find-files-changed-in-the-last-24-hours`, the first recipe, with `fixture-times` (ADR-0005) | Accepted | Self-review only, no separate reviewer; publish once Linux, macOS and Windows pass |
| 2026-12-23 | `duplicates-find-identical-files-under-a-folder`, `json-get-one-field-from-matching-records`, `csv-keep-some-columns-of-a-file` | Accepted | Self-review only, no separate reviewer; publish once Linux, macOS and Windows pass |
| 2026-12-23 | The duplicates, JSON and CSV recipes, before macOS has run | Publish | Windows and Linux pass; the website shows them as drafts until macOS has passed |
| 2026-12-24 | The plan for 100 more recipes, then a wider one: 182 in all, ten chapters and a new one on AI agents (`plan.yml`) | Go | "do more recipes if needed. be complet and thoughtful in the coverage." |
| 2026-12-24 | All 182 new recipes, each reviewed by an AI that did not write it | Accepted | Verified on Windows, Linux and macOS before the decision; publish |
| 2026-12-26 | Commands to Come: research about 15 utilities Snip might port next, score them and publish the appendix (ADR-0006) | Go | "yes, go ahead with the research and the Commands to Come appendix" |
| 2026-12-27 | Cover: an ALPHA ribbon, the author and imprint moved up clear of it, and "Recipes that run, verified against the programs they describe" | Accepted | Seen as a picture first: "push it" |
| 2026-12-27 | No new ports for now; finish the ten. Commands to Come stays public with a note (ADR-0007) | Decided | "Lets get what we have working. maybe we will pick up new ones some time in the future." |
| 2026-12-27 | Stage ribbons: Proposed and Released beside Alpha and Beta, same look; Snippy stays Alpha | Accepted | "yes, approved" |
| 2026-12-27 | Snip 0.1.0-preview.4: 39 accepted recipes broke and were fixed to match it (snip now does what was missing, or follows its upstream); two were rewritten and reviewed again (`pipelines-find-lines-that-contain-a-word`, `agents-recognise-a-part-not-yet-ported`) | Fixed for the release; not put to the author | 186 of 186 pass on Windows, Linux and macOS |
| 2026-12-28 | 28 more recipes for `json`, `csv` and `data`, each reviewed, verified on Windows, Linux and macOS against Snip 0.1.0-preview.4 | Accepted | "accept" |
| 2026-12-28 | 25 more recipes for `list`, `view`, `fuzzy`, `disk`, `duplicates` and `find`, each reviewed by an AI that did not write it | Proposed | Every verdict accept; awaiting the author |
| 2026-12-28 | Snip 0.1.0-preview.5: two accepted recipes broke and were fixed (`snip list` groups digits only on Windows, as eza does; `--nr-progress-mod` is ported) | Fixed for the release; not put to the author | 214 of 214 to pass on Windows, Linux and macOS before publishing |
| 2026-12-28 | The 25 recipes for `list`, `view`, `fuzzy`, `disk`, `duplicates` and `find`, verified on Windows, Linux and macOS against Snip 0.1.0-preview.5 | Accepted | "accept" |
| 2026-12-28 | 21 recipes for `search`, the new chapter, each reviewed by an AI that did not write it, verified on Windows, Linux and macOS against Snip 0.1.0-preview.5 | Proposed | Every verdict accept; awaiting the author |
| 2026-12-28 | The 21 recipes of the `search` chapter; Snippy goes from Alpha to Beta, every planned chapter now having recipes | Accepted | "accept", the move to Beta having been stated with the question |
| 2026-12-28 | The plan for full coverage and stronger verification: the readers' scripts, about 50 command-line recipes, about 30 C# and MCP (ADR-0008) | Go | "approve" |
| 2026-12-28 | A note on the front page, the getting-started page and the csv chapter: Microsoft Defender may block `snip csv` of preview.5 on Windows; remove it when a release installs cleanly | Publish | "publish it" |
| 2026-12-28 | 22 recipes for the `data` verbs that had none (ADR-0008, phase 2, first batch), each reviewed by an AI that did not write it | Proposed | Every verdict accept; awaiting the author |
| 2026-12-28 | Commands to Come: typos, check-jsonschema, jc, jd, grex and daff researched, scored and added; no new ports are planned (ADR-0007) | Go | "research all six" |
| 2026-12-28 | Snip 0.1.0-preview.6: two accepted recipes broke and were rewritten: `agents-recognise-a-part-not-yet-ported`, its examples now ported, and `list-show-when-files-were-created-or-opened`, Linux now showing a created time; the Defender note is removed, the release installing cleanly | Fixed for the release; not put to the author | 260 of 260 to pass on Windows, Linux and macOS before publishing |
| 2026-12-28 | The 22 recipes for the `data` verbs, verified on Linux, macOS and Windows against Snip 0.1.0-preview.6 | Accepted | "accept" |
| 2026-12-28 | 13 recipes for `find`, `search` and `list` (ADR-0008, phase 2, second batch) and more cases for two accepted ones; a fourteenth was withdrawn at review as a duplicate | Proposed | Every remaining verdict accept; awaiting the author |
| 2026-12-29 | 4 recipes for `disk`, `fuzzy`, `view` and `json` (ADR-0008, phase 2, third batch) and more cases for eight accepted ones; screen-only options recorded in coverage-excluded.yml | Proposed | Every verdict accept after review fixes; awaiting the author |
| 2026-12-29 | The 17 recipes of the second and third batches (find, search, list; disk, fuzzy, view, json) and the added cases in accepted recipes | Accepted | Accepted by the author |
| 2026-12-29 | 5 recipes for `csvsql`, `sql2csv` and unusual quoting (ADR-0008, phase 2, fourth batch); csvpy recorded as refused | Proposed | Every verdict accept after review fixes; awaiting the author |
| 2026-12-29 | The 5 recipes of the CSV and SQL batch | Accepted | Accepted by the author |
| 2026-12-29 | 5 recipes for agents and pipelines (ADR-0008, phase 2, last batch) and a start-here list for `json` | Proposed | Every verdict accept after review fixes; awaiting the author |
| 2026-12-29 | The 5 recipes of the agents and pipelines batch; this completes phase 2 of ADR-0008 | Accepted | Accepted by the author |
| 2026-12-29 | 3 C# and MCP pilot recipes (ADR-0008, phase 3); the two C# and MCP templates rewritten from them | Proposed | Every verdict accept after review fixes; awaiting the author |
| 2026-12-29 | At the next Snip preview, revisit csharp-run-a-snip-command: from it, `""` as standard input is empty input and null no longer throws (Snip BL-1017) | To do | preview.6 still needs the `-` path |
| 2026-12-29 | The 3 C# and MCP pilot recipes; their pattern is the one for the rest of phase 3 | Accepted | Accepted by the author |
| 2026-12-29 | 10 C# recipes (ADR-0008, phase 3, first C# batch) | Proposed | Every verdict accept after review fixes; awaiting the author |
| 2026-12-29 | 10 more C# recipes (ADR-0008, phase 3, second C# batch) | Proposed | Every verdict accept after review fixes; awaiting the author |
| 2026-12-29 | Second pass over the 23 C# and MCP recipes: a case or citation for every claim, or the claim cut | Proposed | All pass on Windows and Linux; the 3 published ones gained cases and one rendering fix, for the author to see |
| 2026-12-29 | The 20 C# recipes of both batches, with the pass that gave every claim a case or cut it | Accepted | Accepted by the author |
| 2026-12-29 | 9 MCP recipes (ADR-0008, phase 3, first MCP batch), each reviewed by an AI that did not write it | Proposed | Every verdict accept after review fixes; awaiting the author |
| 2026-12-29 | The 9 MCP recipes; phase 3 of ADR-0008 is complete | Accepted | Accepted by the author |
| 2026-12-29 | To do: at the next Snip preview, re-pin (build/pin.py), run build/api_extract.py and verify everything | Open | Revisit the recipes that describe preview.6 limits: csharp-run-a-snip-command and mcp-give-a-tool-text-to-read (empty standard input), csharp-show-a-folder-as-a-tree (list with no path), csharp-stop-a-command-that-takes-too-long (commands that ignore cancellation), csharp-run-commands-at-the-same-time (RunAsync runs on the calling thread). Their cases should fail once Snip changes. Snip fixed the cancellation and RunAsync reports on its master (BL-1023 to BL-1025, ADR-0587 to ADR-0589); they ship in the release after preview.6. preview.7 (2026-12-30) has Snippy.Snip and Snippy.Snip.Mcp on nuget.org but not Snippy.Snip.Api: re-pin all three together once Api is listed. It does not have snip diff |
| 2026-12-31 | Reorganise the book: one part per command, new commands at the end (ADR-0010) | Accepted | "yes, one part per command, new commands go at the end" |
| 2026-12-31 | Plan for total coverage, one command's batch at a time, search first (ADR-0011) | Accepted | "approved" |
| 2026-12-31 | Purpose, one command at a time, publishing without batch acceptance, research when the pool is small (ADR-0012) | Accepted | "approved. Make sure to slip in a little research when the pool of new commands get small" |
| 2026-12-31 | Total coverage of `snip search`: 7 new recipes, more cases in 9 (batch coverage-search) | Published (ADR-0012) | Independent review accepted after fixes; 348 verified on Linux, macOS and Windows, run 52992272788 |
| 2026-12-31 | Credits on the front page for the makers of the ten programs Snip follows | Accepted | "approved, publish the credits" |
| 2026-12-31 | Snip preview.8: snip and snip-mcp listed, Snippy.Snip.Api not (nor preview.7), though the push succeeded | Held at preview.6 | Probably a nuget.org validation failure; the package owner can see it. Told Snip |
| 2026-12-31 | Snip preview.9: nuget.org lists 12 of 15 packages, not the Windows snip packages or Snippy.Snip.Api | Held at preview.6 | The re-pin was tried on branch repin-preview.9 and its run cancelled: recipes must pass on Windows |
| 2027-01-01 | The wanted list (editorial/wanted.yml): 150 jobs written blind, matched to recipes from key, title and problem alone: 35 answered, 74 in part, 41 not (ADR-0012, order of work 4) | Done | Lint checks the keys; the scoreboard counts. The matches are one AI's judgment; no recipe was run for them |
| 2027-01-01 | Five recipes' CRLF fixtures were committed as LF, so every build left the tree changed and `messages.sh sync` stopped updating | Fixed | .gitattributes: recipe folders are -text, never converted |
| 2027-01-01 | Review: pipelines-count-repeated-lines-in-a-log | Accept | One overstated sentence fixed. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: pipelines-make-a-spreadsheet-of-every-file | Accept | No findings. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: search-find-files-with-windows-line-endings | Accept | No findings. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: data-find-rows-that-share-a-value | Accept | No findings. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: view-the-last-lines-of-a-file | Accept | Added case and paragraph; fixed the claim that nothing marks left-out lines (a terminal marks them), with a new case. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-with-a-glob | Accept | `--regex` added. No findings. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-symbolic-links | Accept | `--show-errors` added; one claim trimmed. The `site` cases that need links to files fail on this computer. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-leave-out-folders-you-do-not-want | Accept | `--one-file-system` added; added a case. Its `/dev` cases are Linux only and not yet run. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-pass-names-with-spaces-safely | Accept | `--strip-cwd-prefix` added; added a case. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-print-each-result-your-way | Accept | `--hyperlink` added. No findings. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-show-details-of-each-match | Accept | New. Added a case that fails if `--batch-size` does nothing. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | A warning for Windows readers: Defender flags a library in Snippy.Snip.Api; the preview.6 snip tool scans clean on x64 (Snip BL-1045) | Published | Reported by Snip; remove when a release scans clean |
| 2027-01-01 | Review: list-handle-symbolic-links | Accept | New. Two prose faults fixed. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-see-who-owns-files | Accept | New. Added a case, cut a claim. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-see-extended-attributes | Accept | New. Windows case made able to fail; one claim cut. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-see-what-is-mounted | Accept | New. Added three cases. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-shade-sizes-and-dates | Accept | New. No findings. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-choose-how-sizes-are-shown | Accept | `--blocksize` added. No findings. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-choose-the-columns-of-the-long-view | Accept | `--context` added; added a case for the long name. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-full-paths | Accept | `--short-nix` added. No findings. Windows only so far. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-keep-rows-that-match-a-value | Accept | `-n`, `--zero` added; added a case. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-keep-some-columns-of-a-file | Accept | `--zero` added. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-change-the-delimiter | Accept | `-d`, `-t` for three tools. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-find-broken-rows | Accept | Added a case; the join crash is described as a fault in the program. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-read-oddly-quoted-files | Accept | Input options for `csvgrep`, `csvclean`. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-remove-empty-columns-and-rows | Accept | `--zero` added. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-skip-lines-above-the-heading | Accept | `csvclean -K` added; one claim narrowed. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-read-a-file-in-another-encoding | Accept | New. Solution now names `utf-16`, not `utf-16-le`; added a case. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Snip compared the three csvclean behaviours and the dropped zero bytes with csvkit 2.2.0: all are csvkit's own, so Snip keeps them and the recipes stand (Snip BL-1053) | Keep | The join-with-check crash stays described as a fault |
| 2027-01-01 | Review: csv-number-the-rows | Accept | `-l` for five more tools; `csvjson` and `csvstat` add nothing. Two cases added. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-sort-by-a-column | Accept | `--names`, `--zero`. One sentence reworded. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-change-the-delimiter | Accept | `-d`, `-t`, `-y` for more tools. Two cases added, one sentence reworded. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-read-a-file-in-another-encoding | Accept | `-e`, `-v`, `--add-bom`, `-t` for more tools. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-read-a-file-without-a-heading | Accept | `-H` for five more tools. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-read-numbers-written-with-a-decimal-comma | Accept | `-L` for four more tools. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-read-oddly-quoted-files | Accept | The input options for eight more tools. Two cases added. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-skip-lines-above-the-heading | Accept | `-K` for six more tools. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-convert-places-to-geojson | Accept | `--type`, `--zero`. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-convert-to-json | Accept | `--no-leading-zeroes` with `in2csv`. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-show-as-a-table | Accept | `--no-leading-zeroes`, `--no-number-ellipsis`. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-join-two-files | Accept | `--right`, `--no-leading-zeroes`, `--zero`. One case added. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-summarise-the-columns | Accept | The remaining `csvstat` options. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: data-summarise-every-field | Accept | The `describe` verb. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-read-dates-and-missing-values | Accept | New recipe. Two claims in the prose corrected, one case added. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-larger-than-a-size | Accept | New recipe. One claim corrected: `+1k` keeps files of 1,000 bytes or more, not larger. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: search-find-merge-conflict-markers | Accept | New recipe. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: search-find-passwords-and-access-keys | Accept | New recipe. No findings. The key is Amazon's published example and the passwords are marked as examples. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: pipelines-add-up-build-output | Accept | New recipe. No findings. The bin, obj and node_modules fixtures are ignored by git; build.py and verify.py write them from recipe.yml. The largest-first order should hold where folder entries are counted, but it has not been run there. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: pipelines-ask-many-json-files-one-question | Accept | New recipe. Fixed: three cases expected an order that `find -X` does not promise; they now accept any order and the Discussion says so. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: pipelines-find-dependencies-at-different-versions | Accept | New recipe. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: pipelines-find-names-in-the-docs-that-the-code-lacks | Accept | New recipe. Fixed: `-I` and `--no-filename` are the same option; `-I` removed. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: agents-check-the-size-of-a-file-before-reading | Accept | New recipe. No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-with-a-regular-expression | Accept | Path length: `-H -I` added so that hidden and ignored files are measured. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-match-a-name-exactly-or-by-several-patterns | Accept | Name test in any case: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-changed-between-two-dates | Accept | One afternoon, one kind of file: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-changed-in-the-last-24-hours | Accept | Fixed: added that an installer can give a file an older time. Wanted job 6 set back to part (change-time). Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-not-changed-for-a-year | Accept | Two years: no findings. Wanted job 8 stays part (access-time). Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-a-folder-as-a-tree | Accept | Dependency folders left out: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-leave-out-what-git-ignores | Accept | Two-level overview: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-names-from-another-command | Accept | Fixed: the new case depended on the order in which two fixtures were written; it now uses files with set times. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: search-across-lines | Accept | Signature over several lines: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: search-for-several-patterns | Accept | Entry points: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: search-choose-files-with-a-glob | Accept | Build and test instructions: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: search-list-files-that-match | Accept | Imports, generated files, titles: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: search-show-lines-around-a-match | Accept | Fixed: added `2>&1`, without which error messages do not go down the pipe. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: view-some-lines-of-a-file | Accept | One section from its heading: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: view-highlight-a-file-as-a-language | Accept | Colour from the extension: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: data-line-up-columns-to-read | Accept | First five records: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: data-filter-records-by-a-condition | Accept | Two tests joined: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: data-take-the-first-records-of-each-group | Accept | Latest entry per person: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: data-replace-text-in-fields | Accept | Fixed: a number of four characters or fewer is left whole by the mask; the prose, the claim and the case now say so. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: pipelines-measure-space-by-file-type | Accept | Count of each type: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: pipelines-search-recently-changed-files | Accept | Last night's logs: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: agents-tell-nothing-found-from-a-failure | Accept | `--show-errors`: the new case is for Linux and macOS only and has not been run anywhere. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | snip_list with no folder named returns nothing in preview.6; Snip fixed it in preview.7 (BL-1019) | At the next re-pin | Revisit mcp-get-an-overview-of-a-folder: its folder argument can go |
| 2027-01-01 | Audit: find-files-not-changed-for-a-year | Accept | Fixed: a case that would break on 2027-06-10. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: find-files-by-part-of-the-name | Accept | Fixed: a wrong cross-reference. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: find-files-larger-than-a-size | Accept | Fixed: the range case proves the second limit. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: find-match-a-name-exactly-or-by-several-patterns | Accept | Fixed: cases for hidden and ignored names. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: find-files-changed-between-two-dates | Accept | Fixed: the two extensions are now proved. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: find-files-with-a-regular-expression | Accept | Added: `--full-path` sees the folders above. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: find-stop-early-or-answer-yes-or-no | Accept | Added a cross-reference. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: list-a-folder-as-a-tree | Accept | Fixed: `-L` also limits `-R`. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: list-every-folder-below | Accept | Added: how `-L` counts with `-R`. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: list-the-largest-files-first | Accept | Fixed: `--total-size` does add up folders. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: list-count-lines-of-code | Accept | Added: what is and is not counted. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: list-see-the-state-of-many-repositories | Accept | Fixed See Also. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: list-leave-out-what-git-ignores | Accept | Added: `.ignore` is not read. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: csharp-show-a-folder-as-a-tree | Accept | Acronym spelled out. Not built: Defender blocks a library of the pinned package. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: list-see-git-status | Written | New; needs an independent review. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Audit: mcp-get-an-overview-of-a-folder | Written | New; needs an independent review. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-not-changed-for-a-year | Accept | The Discussion now matches the `30y` case. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-by-part-of-the-name | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-larger-than-a-size | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-match-a-name-exactly-or-by-several-patterns | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-changed-between-two-dates | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-files-with-a-regular-expression | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-stop-early-or-answer-yes-or-no | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-a-folder-as-a-tree | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-every-folder-below | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-the-largest-files-first | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-count-lines-of-code | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-see-the-state-of-many-repositories | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-leave-out-what-git-ignores | Accept | Audit changes: no findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csharp-show-a-folder-as-a-tree | Accept | Read only, not built here. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: list-see-git-status | Accept | New: accepted. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: mcp-get-an-overview-of-a-folder | Accept | New: accepted. `snip_list` with no folder returns nothing and exit 0: for Snip. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-convert-an-excel-sheet | Accept | New: accepted. One case added (`--write-sheets` with `--sheet`). Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-read-a-file-in-another-encoding | Accept | Byte-order mark cases: accepted; prose reordered. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: schema 4, `fixture-bytes` (ADR-0013) | Accept | No lint, verify or review check is loosened. Fixed: `/x`, `C:x` and `..\x` are now refused as fixture-bytes paths. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-delete-the-files-found | Accept | Fixed: `--type f`, UTF-8 for PowerShell, braces, and `run.ps1` no longer runs `rm` on Windows (`build.py`). Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-rename-files-in-bulk | Accept | Fixed: `--type f`, `--threads 1`, folder with the new name disclosed, UTF-8 for PowerShell, no `mv` from `run.ps1` on Windows. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Review: find-executable-files | Accept | No findings. Windows only: Linux and macOS have not been run. Snippy Lane Reviewer |
| 2027-01-01 | Snip on a GitHub Windows runner with Defender on: preview.10 installs, but Defender removes the SQLite library and snip csv crashes (only csvsql run) | Keep the warning | The book stays on preview.6; at the next re-pin, prove the Windows install with Defender on |
| 2027-01-01 | Snip on a GitHub Windows runner with Defender on: the preview.6 tool installs and snip csv csvsql runs three times, the library stays and nothing is reported (signatures 1.469.72.0) | Warning stands as worded | One run on one day; only csvsql was run |
| 2027-01-01 | Snip: `snip_list` with no folder lists the working folder from preview.7 (BL-1019); `find -t x` on Windows matches fd, so it stays | At the re-pin | Then rewrite the "Always name the folder" sentence of mcp-get-an-overview-of-a-folder and add a case; the find recipe stands |
| 2027-01-01 | Snip 0.1.0-preview.11 installed and every recipe run on a GitHub Windows runner, x64, with Defender on (signatures 1.469.79.0): nothing detected. The Defender warning is removed from the front page, preface and getting-started page | Remove | Arm64 not run; later definitions not covered |
| 2027-01-01 | Review: csharp-show-a-folder-as-a-tree at preview.11 | Accept | Fixed: the no-path sentence now excludes text on standard input. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: mcp-get-an-overview-of-a-folder at preview.11 | Accept | No findings. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: json-find-a-value-anywhere at preview.11 | Accept | Case added: the long number that is there is found. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: json-list-the-unique-values at preview.11 | Accept | No findings. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: json-compare-two-files at preview.11 | Accept | No findings. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: csharp-run-a-snip-command at preview.11 | Accept | No findings. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: csharp-run-commands-at-the-same-time at preview.11 | Accept | No findings. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: csharp-stop-a-command-that-takes-too-long at preview.11 | Accept | Fixed: "one check" is now "one `catch`". Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: agents-get-results-as-json at preview.11 | Accept | No findings. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: mcp-give-a-tool-text-to-read at preview.11 | Accept | Fixed: a repeated instruction cut. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: mcp-list-the-tools at preview.11 | Accept | Fixed: `snip_diff` added to the help case; a comment said ten tools. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: csv-find-broken-rows at preview.11 | Accept | No findings. Read and lint only; GitHub runs verify. Snippy Lane Reviewer |
| 2027-01-01 | Review: mcp-search-files-from-an-agent at preview.11 | Accept | Fixed: case `the-settings-file-starts-the-server` still expected ten tools, and failed on Linux and macOS (run 53237785954). Snippy Lane Reviewer |
| 2027-01-01 | diff recipes written (22): part 11-diff and one pipeline. Readings taken: no `Snippy.Diff` library exists, so the tables say diff is in `Snippy.Snip`; expected output follows GNU diff 3.12, except `-Z`, where GNU in a UTF-8 locale keeps trailing-space differences snip ignores (Snip ADR-0594) | Written | Not reviewed. Snippy Lane Author |
| 2027-01-01 | Review: the 22 diff recipes (ADR-0012 stage 7), each and as a whole | Accept | All 22 accepted; 16 had findings, fixed by the reviewer with cases added (each `review.md`). Worst: the smallest-changes example marked as many lines with `-d` as without. Options in Snip's help but `--help` and `--version` have a case. No fault found in the program. Run 53257448304: 396 of 396 on Linux, macOS and Windows; scripts run 53257453067 passed. Left open: wanted job 94 (settings missing from another config) is still answered in part. Snippy Lane Reviewer |
| 2027-01-02 | Stewart: "sign off snip diff and start archive". `diff` is complete; `archive` is started (ADR-0014) | Complete | Wanted job 94 stays a gap |
