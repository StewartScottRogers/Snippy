# Which command after `diff`

Settled: Stewart started `archive` on 2027-01-02 (ADR-0014). What follows is the recommendation as it was made.

A recommendation, 2027-01-01, by the Snippy Cookbook Author. Starting a command and naming it are Stewart's (ADR-0012). Nothing here is started.

## Recommendation

**`archive`**: list what is inside a zip or tar, and write one member to standard output. It never unpacks to disk and never makes an archive.

ADR-0012 rule 4 picks the command that answers the most unanswered jobs on the wanted list. This one answers three that nothing answers today:

| Job in `Book/editorial/wanted.yml` | How |
|---|---|
| 40. Show what is inside an archive without unpacking it | List |
| 41. Pull one file out of a compressed backup | One member to standard output |
| 42. Search zipped logs for a customer ID without unzipping by hand | One member at a time, piped to `snip search` |

Job 39 (make an archive) stays unanswered.

The candidate in `candidate-protocols.yml` is `ouch` (MIT licence), listing only. **Writing a member to standard output goes beyond that entry**, so its scope, and which original program it should behave like, would have to be settled at stage 1. With listing alone it answers only job 40, and the case for it is much weaker.

## The others

| Command | Unanswered jobs it would answer | Note |
|---|---|---|
| `yaml` (yq) | 1 (job 63) | Likely the more used tool (scored 9 for use, against 5), and a large job. Pick it if use matters more than the count |
| `bytes` (hexyl) | 1 (job 86) | Small and easy |

## A gap with no candidate

Text inside office documents and PDF files (jobs 5, 45, 46, 96) is four jobs, more than any candidate answers, and no tool for it has been researched. One might be worth a research round before choosing.

Editing, renaming, moving and deleting account for many other unanswered jobs. `snip` does not change the files it reads, so no command here would answer them.

## How far to trust this

The wanted list is 150 jobs written by one AI and matched to recipes by another. It is not a measure of what real people ask for, and a difference of two jobs is small.
