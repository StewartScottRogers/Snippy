---
name: human-readable-csharp
description: Enforces maximally human-readable, self-documenting C# code. Use this skill whenever writing, refactoring, or reviewing C# code, classes, methods, or LINQ queries.
---

# Human-Readable C# Guidelines

When writing or refactoring C#, optimize for **human comprehension and plain-English readability** over brevity or cleverness. Code should read like clear prose so another developer can understand its intent without mental gymnastics.

## Core Rules

1. **Name for Domain Intent, Not Mechanics**
   - Use specific, real-world domain terms for classes, methods, and variables (e.g., `CalculateOverdueFee` instead of `ProcessData`).
   - Avoid abbreviations, single-letter variables (except standard loop/LINQ lambdas), and generic suffixes like `Manager`, `Helper`, or `Info`.
   - Phrase booleans as questions using `Is`, `Has`, `Can`, or `Should` (e.g., `bool isEligibleForDiscount`, `user.CanEditOrder`).

2. **Make Types Obvious at a Glance**
   - Use `var` **only** when the exact type is explicitly visible on the right-hand side (`var order = new Order();`).
   - Use explicit types when calling methods or accessing properties (`OrderSummary summary = GetOrderDetails();`) so readers never have to guess types.

3. **Flatten Control Flow with Guard Clauses**
   - Validate edge cases, nulls, and invalid states at the very top of a method and return or throw early.
   - Keep the primary "happy path" aligned to the left margin. Avoid `else` blocks after an early return and prevent nesting deeper than two levels.
   - Keep methods focused on a single responsibility and short enough to read without scrolling.

4. **Use Expressive Modern C# Syntax**
   - Prefer pattern matching (`is`, `not`, `and`, `or`, property patterns) over negated comparisons, nested `if`s, and manual casting (e.g., `if (user is { IsActive: true, Role: not "Guest" })`).
   - Use declarative LINQ method chains formatted one operation per line to express *what* data is needed rather than imperative `for`/`foreach` loops with temporary accumulator lists.
   - Use string interpolation (`$"Order #{orderId}"`) and numeric digit separators (`1_000_000`) for clarity.

5. **Choose Clarity Over Cleverness**
   - Never write nested ternary operators, dense one-liners, or "code golf." Break complex conditions into well-named intermediate boolean variables (e.g., `bool hasValidSubscription = ...`).
   - Write self-documenting code that explains *what* is happening. Reserve comments strictly for explaining *why* a non-obvious business rule or workaround exists.

## Workflow When Generating or Reviewing C#

- **Before writing:** Identify the core domain nouns and verbs.
- **While writing:** Structure methods top-down: guard clauses first, core logic second, return statement last.
- **After writing:** Re-read the code from top to bottom. If any line requires pausing to decipher syntax or trace state, extract a helper method or an explanatory local variable.
