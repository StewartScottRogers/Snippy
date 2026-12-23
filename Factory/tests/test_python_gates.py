# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../../Book/LICENSE-CODE.txt.
"""The gates run `python3 ...` with the Python running the factory, so they work where python3 does not exist."""
import os, sys, tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / "Factory"))
import factory as f

ctx = {"cfg": {"gates_timeout_minutes": 2}}
results = []
def check(name, cond):
    results.append(bool(cond)); print(("PASS " if cond else "FAIL ") + name)

with tempfile.TemporaryDirectory(prefix="python gates ") as tmp:
    out, script = Path(tmp) / "out.txt", Path(tmp) / "script.py"
    script.write_text("import sys\nopen(sys.argv[1], 'w', encoding='utf-8').write(sys.executable)\nsys.exit(int(sys.argv[2]))\n",
                      encoding="utf-8")
    old = os.environ["PATH"]
    os.environ["PATH"] = tmp          # no python3 to be found
    try:
        passed = f.command(f'python3 "{script}" "{out}" 0')(ctx)
        failed = f.command(f'python3 "{script}" "{out}" 3')(ctx)
    finally:
        os.environ["PATH"] = old
    check("a python3 gate passes with no python3 on PATH", passed == "")
    check("it ran the factory's own Python", out.exists() and Path(out.read_text(encoding="utf-8")).samefile(sys.executable))
    check("a failing script still fails the gate", "exited 3" in failed)

check("the gate keeps its readable name", f.LINT.__name__ == "python3 Book/build/lint.py")
recipe = next(ROOT.glob("Book/parts/*/chapters/*/recipes/*/recipe.yml")).parent
check("the review brief names the Python to use", sys.executable in f.review_brief(recipe))

print(f"{sum(results)} of {len(results)} passed")
sys.exit(0 if all(results) else 1)
