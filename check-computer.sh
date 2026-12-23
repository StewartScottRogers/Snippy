#!/bin/sh
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0.
# Reports what this computer still needs to work on Snippy. It changes nothing.
#   sh check-computer.sh       (Windows: run it in Git Bash)
# Exit 0: everything required is here. Exit 1: something required is missing.
# How to install each thing: Documentation/New-Computer.md
cd "$(dirname "$0")" || exit 1
missing=0
ok()   { echo "ok       $1"; }
need() { echo "MISSING  $1"; missing=$((missing + 1)); }
note() { echo "note     $1"; }
has()  { command -v "$1" >/dev/null 2>&1; }

if [ -n "${GIT_DIR:-}" ]; then
  need "GIT_DIR is set to '$GIT_DIR', which breaks git here: unset it, and restart the program that set it"
  unset GIT_DIR
fi
if has git && git rev-parse --git-dir >/dev/null 2>&1; then
  ok "git, in a clone"
  if [ -n "$(git config user.name)" ] && [ -n "$(git config user.email)" ]; then ok "git name and email"
  else need "git name and email (git config --global user.name / user.email)"; fi
  [ -z "$(git status --porcelain)" ] || note "uncommitted changes exist only on this computer"
  [ -z "$(git log --branches --not --remotes --oneline)" ] || note "unpushed commits exist only on this computer"
  [ -z "$(git stash list)" ] || note "stashes exist only on this computer"
else
  need "git, in a clone of the repository"
fi

# Windows has a python3 that only opens the Store, so run it rather than look for it.
py=
for p in python3 python; do
  if "$p" -c 'import sys; sys.exit(sys.version_info < (3, 12))' >/dev/null 2>&1; then py=$p; break; fi
done
if [ -n "$py" ]; then
  ok "Python 3.12 or newer ($py)"
  for m in yaml:pyyaml pygments:pygments segno:segno; do
    if "$py" -c "import ${m%%:*}" >/dev/null 2>&1; then ok "Python package ${m##*:}"
    else need "Python package ${m##*:} ($py -m pip install ${m##*:})"; fi
  done
else
  need "Python 3.12 or newer, with pyyaml, pygments and segno"
fi

if has dotnet && dotnet --list-sdks 2>/dev/null | grep -q '^10\.'; then ok ".NET 10 SDK"; else need ".NET 10 SDK"; fi
if has node; then ok "Node.js"; else need "Node.js"; fi
if has asciidoctor; then ok "asciidoctor"; else need "asciidoctor (npm install -g asciidoctor)"; fi
if has npm && [ -d "$(npm root -g 2>/dev/null)/playwright" ]; then ok "playwright"
else need "playwright (npm install -g playwright, then playwright install chromium)"; fi
if ! has gh; then need "GitHub CLI (gh)"
elif gh auth status >/dev/null 2>&1; then ok "GitHub CLI, signed in"
else need "GitHub CLI sign-in (gh auth login)"; fi

if has claude; then ok "Claude Code"; else note "no Claude Code; the factory needs it, or another agent set in Factory/factory.yml"; fi
if [ -d ../Snip/Tasks ]; then ok "Snip cloned beside this repository"
else note "no Snip clone beside this repository; the factory needs it to file program tasks"; fi

echo
if [ "$missing" -eq 0 ]; then echo "Ready."; else echo "$missing missing. See Documentation/New-Computer.md"; exit 1; fi
