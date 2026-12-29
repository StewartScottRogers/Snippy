#!/usr/bin/env python3
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Get the pinned Snip programs (build/packages.yml) ready for verify, on this machine or in CI.

Installs the .NET tools Snippy.Snip (snip) and, with --mcp, Snippy.Snip.Mcp (snip-mcp) from nuget.org at
exactly the versions the book pins, into folders of their own under --out: what a reader installs, and
nothing global changes. Writes <out>/env.sh for a shell; --github-env exports the same values to a
GitHub Actions job.

Usage:  python3 build/fetch_pins.py --out DIR [--mcp] [--github-env]
Then:   . DIR/env.sh && python3 build/verify.py ...
Needs:  the .NET 10 SDK.
"""
import argparse, os, shlex, shutil, subprocess, sys
from pathlib import Path
from recipes import pinned_packages

EXE = ".exe" if os.name == "nt" else ""
SNIP, MCP = ("Snippy.Snip", "snip", "SNIPPY_SNIP"), ("Snippy.Snip.Mcp", "snip-mcp", "SNIPPY_SNIP_MCP")


def install(package, command, version, folder):
    """Install one .NET tool at exactly this version, unless the folder already holds it."""
    program = folder / (command + EXE)
    # On Windows some packages (Snippy.Snip.Mcp) install a .cmd instead of an .exe.
    script = folder / (command + ".cmd")
    if EXE and script.exists() and not program.exists():
        program = script
    if program.exists() and (folder / ".store" / package.lower() / version).is_dir():
        return program
    shutil.rmtree(folder, ignore_errors=True)      # made by an earlier run of this script, for another pin
    r = subprocess.run(["dotnet", "tool", "install", package, "--version", version, "--tool-path", str(folder)],
                       capture_output=True, text=True)
    if EXE and not program.exists() and script.exists():
        program = script
    if r.returncode or not program.exists():
        sys.exit(f"{package} {version} did not install: {(r.stderr or r.stdout).strip()}")
    return program


def main():
    ap = argparse.ArgumentParser(description="Install the pinned Snip tools for verify.")
    ap.add_argument("--out", required=True, help="a folder for the tools and env.sh")
    ap.add_argument("--mcp", action="store_true", help="also install snip-mcp, for mcp recipes")
    ap.add_argument("--github-env", action="store_true", help="export the paths to a GitHub Actions job")
    args = ap.parse_args()
    out, pins, env = Path(args.out).resolve(), pinned_packages(), {}
    for package, command, variable in [SNIP] + ([MCP] if args.mcp else []):
        if not pins.get(package):
            sys.exit(f"{package} is not pinned in build/packages.yml")
        env[variable] = str(install(package, command, str(pins[package]), out / "tools" / command))
        print(f"{package} {pins[package]}: {env[variable]}")
    (out / "env.sh").write_text("".join(f"export {k}={shlex.quote(v)}\n" for k, v in env.items()),
                                encoding="utf-8", newline="\n")
    if args.github_env:
        with open(os.environ["GITHUB_ENV"], "a", encoding="utf-8") as f:
            f.writelines(f"{k}={v}\n" for k, v in env.items())


if __name__ == "__main__":
    main()
