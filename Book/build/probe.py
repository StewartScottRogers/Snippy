#!/usr/bin/env python3
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Try a claim before writing it: run commands in a fresh temporary folder and see what happens.

  python3 build/probe.py "<command>" ["<command>" ...]

A leading snip is the pinned build (SNIPPY_SNIP). PROBE_FILES="rel=content|..." makes files first (\\n for
a new line); PROBE_TIMES="rel=2026-01-15 12:00|..." gives them modification times (local time).
Output is cut to 1,200 characters a stream; PROBE_FULL=1 prints it all.
"""
import datetime, os, shutil, subprocess, sys, tempfile
from pathlib import Path
from recipes import TIME_FORMAT
from verify import set_fixture_times, write_fixtures


def pairs(variable):
    return dict(p.split("=", 1) for p in os.environ.get(variable, "").split("|") if "=" in p)


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    limit = None if os.environ.get("PROBE_FULL") == "1" else 1200
    root = Path(tempfile.mkdtemp(prefix="snippy-probe-"))
    try:
        write_fixtures(root, {k: v.replace("\\n", "\n") for k, v in pairs("PROBE_FILES").items()})
        set_fixture_times(root, {k: datetime.datetime.strptime(v, TIME_FORMAT) for k, v in pairs("PROBE_TIMES").items()})
        for shown in sys.argv[1:]:
            command = f'"{os.environ["SNIPPY_SNIP"]}" {shown[5:]}' if shown.startswith("snip ") else shown
            try:
                r = subprocess.run(command, shell=True, cwd=root, capture_output=True, text=True, timeout=30)
                print(f"$ {shown}\n  exit {r.returncode}\n  out {r.stdout[:limit]!r}\n  err {r.stderr[:limit]!r}")
            except subprocess.TimeoutExpired:
                print(f"$ {shown}\n  TIMED OUT")
    finally:
        shutil.rmtree(root, ignore_errors=True)


if __name__ == "__main__":
    main()
