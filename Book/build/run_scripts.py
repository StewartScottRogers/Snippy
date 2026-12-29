#!/usr/bin/env python3
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Run the scripts a reader copies (ADR-0008): every recipe's run.sh and run.ps1, each in an empty
folder that holds only the script and the files the recipe shows in full, and compare what it prints
and how it exits with the Solution case. verify.py runs the cases; this runs what the book prints.

Usage:  python3 build/run_scripts.py [-j N] [--shell sh|pwsh|powershell] [key ...]
        (without --shell, each system's readers: sh on Linux and macOS, with pwsh as well; on Windows
        pwsh and Windows PowerShell)
Exit:   0 when every script did what its Solution says; 1 otherwise, each failure printed.
"""
import os, re, shutil, subprocess, sys, tempfile
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
from recipes import recipes, solution_case
import verify


def command(shell):
    if shell == "sh":
        return [verify.BINS.get("sh", "sh"), "./run.sh"]
    # -File would lose the exit code of the last program the script ran.
    return [shutil.which(shell), "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass",
            "-Command", "& ./run.ps1; exit $LASTEXITCODE"]


def run(recipe, spec, shell):
    """None when the script did what the Solution says, else what differed."""
    sol = solution_case(spec)
    if sol.get("platforms") and verify.PLATFORM not in sol["platforms"]:
        return None
    if "run" not in sol and "program" not in sol:
        return None
    exp = sol["expect"]
    with tempfile.TemporaryDirectory(prefix="snippy-script-", ignore_cleanup_errors=True) as folder:
        root = Path(folder).resolve()
        script = "run.sh" if shell == "sh" else "run.ps1"
        shown = re.findall(r"(?m)^include::([^.\[][^\[]*)\[", (recipe / "recipe.adoc").read_text(encoding="utf-8"))
        for name in [script, *shown, *([sol["program"]] if "program" in sol else [])]:
            (root / name).parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(recipe / name, root / name)
        # A C# program is built by its first run, and an mcp one starts snip-mcp by name.
        env = None
        if verify.mcp_hosts(spec):
            env = dict(os.environ, PATH=str(verify.hosts_on_path(verify.BINS)) + os.pathsep + os.environ.get("PATH", ""))
        r = verify.run_bounded(command(shell), False, root, max(sol.get("timeout", 30), 60 if "run" in sol else 300), env)
        if isinstance(r, verify.StillRunning):
            return f"timed out{r}"
        problems = []
        # run.sh ends with "|| true" when the Solution is meant to fail.
        expected_exit = 0 if shell == "sh" else exp.get("exit", 0)
        if r.returncode != expected_exit:
            problems.append(f"exit {r.returncode}, expected {expected_exit}")
        if "stdout" in exp and r.stdout != exp["stdout"]:
            problems.append(f"stdout {r.stdout[:400]!r}, expected {exp['stdout'][:400]!r}")
        if "stdout-matches" in exp and not re.search(exp["stdout-matches"], r.stdout, re.S):
            problems.append(f"stdout {r.stdout[:400]!r} does not match /{exp['stdout-matches']}/")
        if problems and r.stderr.strip():
            problems.append("stderr began: " + " | ".join(r.stderr.strip().splitlines()[:3])[:400])
        return "; ".join(problems) or None


def todo_recipes(keys):
    return [(recipe, spec, None) for _, _, recipe, spec in recipes() if not keys or spec["key"] in keys]


def main():
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")     # what snip prints, whatever the code page
    args, jobs, shells = sys.argv[1:], 4, []
    while args and args[0].startswith("-"):
        flag, value = args.pop(0), args.pop(0)
        if flag == "-j":
            jobs = int(value)
        elif flag == "--shell":
            shells.append(value)
        else:
            sys.exit(__doc__)
    if not shells:
        shells = ["pwsh", "powershell"] if verify.WINDOWS else ["sh", "pwsh"]
    shells = [s for s in shells if s == "sh" or shutil.which(s)]
    verify.BINS["snip"] = verify.binary("snip")
    if any(verify.mcp_hosts(spec) for _, spec, _ in todo_recipes(args)):
        verify.BINS["snip-mcp"] = verify.binary("snip-mcp")
    verify.put_pinned_first(verify.BINS)
    todo = [(recipe, spec, shell) for _, _, recipe, spec in recipes()
            if not args or spec["key"] in args for shell in shells]
    with ThreadPoolExecutor(jobs) as pool:
        found = list(pool.map(lambda t: run(*t), todo))
    for shell in shells:
        ran = [why for (_, _, s), why in zip(todo, found) if s == shell]
        print(f"{shell}: {sum(w is None for w in ran)} of {len(ran)} as the Solution says")
    for (_, spec, shell), why in zip(todo, found):
        if why:
            print(f"FAILED {shell} {spec['key']}: {why}")
    sys.exit(1 if any(found) else 0)


if __name__ == "__main__":
    main()
