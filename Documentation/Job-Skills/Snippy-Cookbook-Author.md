Copyright (c) 2026 Stewart Rogers

# Job-skill notes: Snippy Cookbook Author

Asked for by the Chief of Staff, 2026-12-31: research the title, keep notes, propose changes to the job description.

## What the research says

First round, 2027-01-01. It rests on search summaries of the pages, not on a full reading of them.

| Finding | Where | What it means here |
|---|---|---|
| A how-to guide serves a competent reader with one real task, and leaves the full list of options to reference | [Diátaxis](https://diataxis.fr/how-to-guides/) | Total option coverage (ADR-0011) pulls the other way. Cases may prove every option; a Discussion should say only what helps with its task |
| A how-to guide warns of likely surprises and says what to do about them | [Diátaxis](https://diataxis.fr/how-to-guides/) | Refusals, failures and antivirus alerts belong in the recipe the reader meets them in |
| Examples that run in CI stay true when the program changes | [Temporal](https://temporal.io/blog/how-to-keep-docs-code-examples-from-breaking-when-sdks-change), [Deno](https://docs.deno.com/runtime/test/doc_tests/) | The book already does this |
| Documentation is measured by whether readers finish their task | [daily.dev](https://daily.dev/blog/5-metrics-to-measure-documentation-quality) | Nothing here measures it. The wanted list was written by one AI and matched by another, so it is not evidence about readers |

Not found: any good source on how AI agents use documentation.

## What this book has taught

- A verified recipe does not prove the reader can install the program: preview.10 passed its release run, and Defender then removed a library it needs.
- A claim about a platform that was not run must say so.

## Proposed changes to the job description

| Change | State |
|---|---|
| At each re-pin, prove on a clean GitHub Windows runner with Defender on that the book's install steps work, and that each command in the book runs | Approved by the author, 2027-01-01; added to `CLAUDE.md` |
| When auditing a Discussion, cut what does not help with the recipe's task | Approved by the author, 2027-01-01, as audit practice |
| Find evidence of what real readers ask for, to check the wanted list against | Proposed; not started |

Snippy Cookbook Author
