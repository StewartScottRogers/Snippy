#!/usr/bin/env python3
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Where the book stands against its purpose (PURPOSE.md, ADR-0012), counted from the repository.

Usage:  python3 build/scoreboard.py
The coverage figure is the last one build/coverage.py wrote; "proven" is what build/verify_results.py says.
"""
import re
from collections import Counter
import yaml
from recipes import BOOK

ROOT = BOOK.parent


def main():
    line = (ROOT / "Documentation" / "Planning" / "Line.md").read_text(encoding="utf-8")
    for field in ("Command", "Stage", "Waiting on", "Waiting on the author"):
        print(f"{field}: {re.search(rf'(?m)^- {field}: (.*)$', line)[1]}")
    plan = yaml.safe_load((BOOK / "editorial" / "plan.yml").read_text(encoding="utf-8"))["recipes"]
    print("Recipes: " + ", ".join(f"{n} {s}" for s, n in sorted(Counter(r["status"] for r in plan).items())))
    report = (BOOK / "references" / "coverage.md").read_text(encoding="utf-8")
    rows = re.findall(r"(?m)^\| `[^`]+` \| (\d+) \| (\d+) \|", report)
    print(f"Options and verbs named by a case: {sum(int(a) for a, _ in rows)} of {sum(int(b) for _, b in rows)}")
    pool = yaml.safe_load((BOOK / "references" / "candidate-protocols.yml").read_text(encoding="utf-8"))["candidates"]
    n = sum(1 for c in pool if c["status"] == "candidate")
    print(f"Candidate commands: {n}" + (" (under 10: do a research round)" if n < 10 else ""))
    wanted = BOOK / "editorial" / "wanted.yml"
    if not wanted.exists():
        print("Wanted jobs answered: no wanted list yet")
        return
    answers = Counter(j["answer"] for j in yaml.safe_load(wanted.read_text(encoding="utf-8"))["jobs"])
    print(f"Wanted jobs answered: {answers['yes']} of {sum(answers.values())} ({answers['part']} more in part)")


if __name__ == "__main__":
    main()
