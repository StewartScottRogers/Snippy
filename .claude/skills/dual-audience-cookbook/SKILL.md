---
name: dual-audience-cookbook
description: Enforce a strict separation between human-readable programming cookbook documentation and ultra-concise, high-density AI/LLM reference artifacts. Use whenever writing, refactoring, or reviewing website content, markdown pages, or code recipes.
---

# Dual-Audience Programming Cookbook Standard

Every cookbook entry on this site serves two distinct consumers: **human developers** who need mental models, context, and readable code, and **AI agents** that need zero-fluff, token-minimal specifications (`llms.txt`, JSON schemas, or hidden/linked machine blocks).

Never compromise one audience for the other. Apply the rules below based on the target layer.

---

## Layer 1: Human-Readable Content (Web Pages & Visible Code)

Write for a tired developer scanning a page to solve a real problem. Prioritize clarity, domain language, and immediate comprehension over cleverness or brevity.

### Prose & Structure
- **Lead with the "Why" and "When":** Open every recipe with 2–3 plain-English sentences explaining what problem this solves, when to use it, and when *not* to use it.
- **No Wall-of-Text Explanations:** Break multi-step setups into numbered steps with bold action verbs. Use short paragraphs (3 lines max).
- **Explain Trade-offs Explicitly:** Call out gotchas, performance traps, and edge cases in plain language rather than assuming the reader will infer them from the code.

### Code Examples
- **Domain-Driven Naming:** Use concrete, real-world identifiers (`invoiceTotal`, `retryAttemptCount`, `userSession`) instead of abstract placeholders (`foo`, `bar`, `data`, `res`, `tmp`).
- **Self-Documenting Variables:** Name booleans as questions (`isExpired`, `hasWriteAccess`, `shouldRetry`). Make types explicit whenever inference hides what a value actually is.
- **Guard Clauses Over Deep Nesting:** Return or exit early on invalid states so the happy path stays flat and readable.
- **Purposeful Comments:** Do not narrate *what* syntax does (`// loop through items`). Comment *why* a non-obvious constraint or workaround exists (`// API rate-limits burst requests above 5/sec`).

---

## Layer 2: AI-Readable Artifacts (`llms.txt`, Raw Specs, & Agent Blocks)

Strip every token that does not carry structural, behavioral, or constraint information. Treat this layer like compressed protocol data.

### Formatting & Density Rules
- **Zero Conversational Filler:** Omit greetings, intros, transitions, analogies, and motivational framing.
- **Telegraphic Syntax:** Use sentence fragments, `KEY: VALUE` pairs, arrow notation (`Input -> Transform -> Output`), and dense tables instead of prose paragraphs.
- **Canonical Signatures Only:** Provide exact function signatures, types, CLI flags, environment variables, and invariant rules without tutorial scaffolding.
- **Explicit Constraints & Failure Modes:** List hard limits, error codes, idempotency rules, and edge-case behaviors as terse bullet points (`ERR_TIMEOUT: retry w/ exp backoff, max 3`).
- **Deduplicate Context:** Never repeat information already expressed in types or schemas. Use compact identifiers and symbol references.

---

## Execution Checklist

Before finalizing any cookbook page or generation task, verify:
1. **Human Layer:** Can a developer understand *when* to use this recipe and trace the code without looking up external docs?
2. **Human Layer:** Are all variable names descriptive, guard clauses flat, and gotchas explained in plain English?
3. **AI Layer:** Is the companion AI specification (`llms.txt` / raw block) completely free of filler words, prose transitions, and redundant examples?
4. **Separation:** Are the two layers cleanly separated (e.g., visible HTML/Markdown for humans; dedicated `llms.txt`, `.md` raw routes, or structured metadata blocks for agents) so neither pollutes the other?
