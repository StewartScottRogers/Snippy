# ADR-0001: Snippy follows Surly's method, and Surly's decisions carry over

## Status

Accepted, 2026-12-17.

## Context

Snippy is the sibling of Surly (https://github.com/StewartScottRogers/Surly): a cookbook in the same form, published by the same imprint, written by the same kind of factory, for a different program. Surly took 32 decisions to settle its method. Most of them are about the method and hold here unchanged; some are about Surl, Curl or network protocols and do not.

## Decision

1. This repository starts as a copy of Surly's scaffold (the book's build, site, templates, factory and workflows) with none of its recipes, and a `Snip/` placeholder where Surly has `Curl/` and `Surl/`.
2. Surly's decision records are kept, unchanged, in `Surly/` beside this file. Each one that is about the method applies to Snippy, reading `surl` and `curl` as `snip` and "protocol" as "command": licensing per folder (Surly ADR-0001), the Oh Really Media imprint and one identity file (0002), attribution first and the licence split (0003), AsciiDoc and recipes keyed not numbered (0004), the recipe as an executable specification (0005), the factory (0006), C# and MCP recipes (0008), the book follows the nuget.org packages (0010), program tasks (0011, 0012), the memory limit (0013), the path for agents (0014, 0020, 0027, 0032), verify results on the site (0016, 0028, 0030), factory gates (0018), MSTest (0019), coloured code (0021), readable C# (0022), the API reference (0029).
3. Surly decisions that are about its programs or its history do not apply: the Curl review migration and its folder names (0015, 0017, 0026), the Gila monster cover (0007, replaced by ADR-0002 here), the protocol triplets and Protocols to Come (0023, 0024; see ADR-0003 here), `{{dir}}` for `file://` URLs (0025), and which curl runs a record (0031).
4. Snippy's own decisions are numbered from ADR-0001 in this folder. Where one changes a carried-over Surly decision, it says so.

## Consequences

- One method across both books: a writer, reviewer or agent who knows Surly knows Snippy.
- Nothing is re-argued that Surly already settled; a Snippy decision exists only where Snippy differs.
