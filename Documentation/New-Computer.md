# Working from a new computer

Everything the project needs is in this repository or installed from the internet. Nothing is copied from the old computer.

## Set up

1. Install the tools:

   | Tool | Windows | macOS, with Homebrew |
   |---|---|---|
   | Git | `winget install Git.Git` | `brew install git` |
   | Python 3.12 or newer | `winget install Python.Python.3.12` | `brew install python` |
   | .NET 10 SDK | `winget install Microsoft.DotNet.SDK.10` | `brew install --cask dotnet-sdk` |
   | Node.js LTS | `winget install OpenJS.NodeJS.LTS` | `brew install node` |
   | GitHub CLI | `winget install GitHub.cli` | `brew install gh` |

   On Linux, use the distribution's packages or each tool's own site. Open a new terminal afterwards.

2. Clone both repositories into the same parent folder. It can be anywhere:

   ```
   git clone https://github.com/StewartScottRogers/Snippy
   git clone https://github.com/StewartScottRogers/Snip
   ```

3. Install the libraries the book build uses. On Windows, use `python` for `python3`:

   ```
   python3 -m pip install pyyaml pygments segno
   npm install -g asciidoctor playwright
   playwright install chromium
   ```

   If pip refuses because the Python is managed by the system, make a virtual environment outside the repository and activate it first.

   The build finds playwright through `NODE_PATH`: set it to the folder `npm root -g` prints.

4. Tell Git who you are, and sign in to GitHub:

   ```
   git config --global user.name "Stewart Rogers"
   git config --global user.email "StewartScottRogers@users.noreply.github.com"
   gh auth login
   ```

5. In the Snippy folder, run `sh check-computer.sh` (on Windows, in Git Bash). It changes nothing and lists what is still missing.

On Windows, `hrdrClaudeNative.cmd` installs Git, Node.js, Claude Code, herdr, asciidoctor and playwright by itself, and starts Claude. It does not install Python, .NET or the GitHub CLI, or set the Git name and email.

## Sign-ins

No secret is kept in the repository. Each of these is a fresh sign-in on each computer: GitHub (`gh auth login`), Claude Code (asked on first run) and, if used, ByteRover (`brv login`). The website is published by GitHub Actions with its own token, so publishing needs none.

## Retire a computer

1. In each clone, run `git status`, `git stash list` and `git log --branches --not --remotes`. Commit and push whatever they show that is worth keeping; `check-computer.sh` notes the same things for this clone.
2. Move anything worth keeping from an assistant's local memory into this repository.
3. Sign out: `gh auth logout`, and `/logout` in Claude Code. Remove the computer's sessions in the GitHub and Claude account settings.

Ignored files (`Book/out/`, `Book/generated/`, `verified.yml` and the like) are rebuilt and need no copy.
