#!/usr/bin/env python3
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Which options of snip, and which verbs of snip data, do the recipes' cases run (ADR-0008)?

The options come from the pinned program's own help; an option counts when a case's command line for
that command names it, in its long or its short form. references/coverage-excluded.yml names the ones
no recipe is asked for, with the reason. The count is a guide to what is missing, not proof that a
case tests what the option does.

Usage:  python3 build/coverage.py [output.md]   (default: references/coverage.md)
Exit:   0 when written; 1 when the program could not give its help for some command.
"""
import re, subprocess, sys
from pathlib import Path
import yaml
from recipes import BOOK, recipes
import verify

CSV_TOOLS = ("csvclean csvcut csvformat csvgrep csvjoin csvjson csvlook csvpy csvsort csvsql csvstack csvstat "
             "in2csv sql2csv").split()
COMMANDS = ["find", "list", "search", "view", "fuzzy", "duplicates", "disk", "json", *CSV_TOOLS, "diff"]
# "-x, --long", "-d DELIMITER, --delimiter DELIMITER" or "--long" at the start of a help line.
SHORT_LINE = re.compile(r"(?m)^  -([A-Za-z0-9])  ")
OPTION_LINE = re.compile(r"(?m)^ {0,10}(?:[-+]([A-Za-z0-9.@])(?:[ =]?[A-Z_<\[][^\s,]*)?,\s+)?(--[A-Za-z][A-Za-z0-9-]*)")


def help_text(snip, *args):
    p = subprocess.run([snip, *args], capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=60)
    if "Unhandled exception" in p.stderr:
        return None
    return p.stdout + p.stderr


def command_lines():
    """What each command (a csv tool by its own name) is run with, over every case of every recipe."""
    lines = {}
    for _, _, _, spec in recipes():
        for case in spec["cases"]:
            for segment in re.split(r"\bsnip +", case.get("run", ""))[1:]:
                words = re.split(r"\|| && ", segment)[0].split()
                if not words:
                    continue
                name = words[1] if words[0] == "csv" and len(words) > 1 else words[0]
                lines[name] = lines.get(name, "") + " " + " ".join(words) + "\n"
    return lines


def used(option, short, text):
    if re.search(re.escape(option) + r"(?![A-Za-z0-9-])", text):
        return True
    # A short form alone or in a bundle, as -l or -la.
    return bool(short and re.search(r"(?<![\w-])-[A-Za-z0-9]*" + re.escape(short) + r"(?![A-Za-z-])", text))


def main():
    output = Path(sys.argv[1]) if len(sys.argv) > 1 else BOOK / "references" / "coverage.md"
    excluded = yaml.safe_load((BOOK / "references" / "coverage-excluded.yml").read_text(encoding="utf-8"))
    snip = verify.binary("snip")
    run, rows, missing, failed = command_lines(), [], [], []

    def measure(name, items, covered):
        skip = {**excluded.get("all", {}), **excluded.get(name, {})}
        wanted = [i for i in items if i not in skip]
        left = sorted(i for i in wanted if not covered(i))
        rows.append(f"| `{name}` | {len(wanted) - len(left)} | {len(wanted)} | {len(items) - len(wanted)} |")
        if left:
            missing.append(f"## `{name}`\n\n" + ", ".join(f"`{i}`" for i in left))

    for name in COMMANDS:
        text = help_text(snip, "csv", name, "--help") if name in CSV_TOOLS else help_text(snip, name, "--help")
        if text is None:
            failed.append(name)
            continue
        options = {}
        if name == "diff":      # diff's help puts several spellings and options on one line
            for line in text.splitlines():
                longs = re.findall(r"(?<![\w-])--[a-z][a-z-]*", line)
                short = re.match(r"  -([A-Za-z])[ ,]", line)
                for long in longs:
                    options.setdefault(long, short[1] if short and len(longs) == 1 else "")
        for short, long in (OPTION_LINE.findall(text) if name != "diff" else []):
            options.setdefault(long, short)
        if not options:     # duplicates has short options only, as duff
            options = {f"-{o}": o for o in SHORT_LINE.findall(text)}
        measure(name, list(options), lambda o: used(o, options[o], run.get(name, "")))
    data = help_text(snip, "--ai-help", "data")
    verbs = data and re.search(r"Verbs ported: (.*?)\.\n", data, re.S)
    if verbs:
        measure("data (verbs)", [v.strip() for v in verbs[1].replace("\n", " ").split(",")],
                lambda v: bool(re.search(r"(?<![\w-])" + re.escape(v) + r"(?![\w-])", run.get("data", ""))))
    else:
        failed.append("data")

    version = verify.version(snip)
    report = ["# Coverage", "",
              f"Written by `build/coverage.py` from snip {version}; do not edit. An option or verb is covered when a "
              "case runs it. Excluded ones and their reasons are in `coverage-excluded.yml`.", "",
              "| Command | Covered | Wanted | Excluded |", "|---|---|---|---|", *rows, "",
              "# Not covered yet", "", "\n\n".join(missing) or "Nothing."]
    if failed:
        report += ["", "# Not measured", "", "No help from the program for: " + ", ".join(failed) + "."]
    output.write_text("\n".join(report) + "\n", encoding="utf-8", newline="\n")
    print("\n".join(rows))
    if failed:
        print("not measured:", ", ".join(failed))
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
