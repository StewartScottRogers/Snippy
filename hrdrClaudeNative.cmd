@echo off
REM  Pull this repository's changes first (Messages\README.md), then start this file again, because the
REM  pull may have replaced it. The brackets make cmd read all of it before the pull. It never stops the launch.
if defined MESSAGES_PULLED goto :messages_pulled
setlocal DisableDelayedExpansion
set "MESSAGES_PULLED=1"
where git >nul 2>nul && if exist "%~dp0Messages\messages.sh" (
    git -C "%~dp0." -c "alias.messages=!sh Messages/messages.sh" messages pull
    call "%~f0" %*
    exit /b
)
endlocal
:messages_pulled
set "MESSAGES_PULLED="
setlocal DisableDelayedExpansion

REM  This file's full path, taken before the folder changes: the :portable routine
REM  reads the PowerShell kept at the end of this file through it.
set "SELF=%~f0"

REM  Anchor to this script's own folder so every step runs relative to where the
REM  .cmd lives, not the caller's current directory (%~dp0 is that folder, with a
REM  trailing backslash). This makes the launched herdr server and all path
REM  detection deterministic no matter where the script is invoked from.
cd /d "%~dp0"

REM =============================================================================
REM  hrdrClaudeNative.cmd  --  one-file portable Claude-in-herdr dev bootstrap
REM =============================================================================
REM
REM  WHAT THIS IS
REM  ------------
REM  A single, self-contained batch file. Email it to yourself, run it on a bare
REM  Windows machine, and in one execution it stands up a working dev environment
REM  for the Snippy project -- no other files required.
REM
REM  It performs these steps, each a no-op if already satisfied:
REM
REM      [1/7] Ensure git            (winget, or a portable copy from GitHub)
REM      [2/7] Ensure Node.js / npm  (the newest LTS: winget, or a portable copy
REM                                   from nodejs.org)
REM      [3/7] Ensure Claude Code    (installs/updates via npm, plus ByteRover's MCP server)
REM      [4/7] Ensure herdr          (installs/updates the terminal multiplexer)
REM      [5/7] Clone / update repo   (into %USERPROFILE%\Snippy), then the Node.js
REM                                  libraries its book build uses (asciidoctor,
REM                                  playwright and playwright's Chromium)
REM      [6/7] Ensure herdr server   (starts a compatible one if needed)
REM      [7/7] Launch Claude         (as a tracked pane anchored to the repo)
REM
REM  Claude shows up as a tracked "Claude" pane in herdr's sidebar; its live state
REM  (idle / working / blocked) is reported by herdr's native Claude integration
REM  hook. Step [4/7] guarantees both the "claude" and "copilot" integration hooks
REM  are installed, running each install unless status confirms it already is.
REM
REM  WHERE IT RUNS THE REPO FROM
REM  ---------------------------
REM  * Saved in the ROOT of ANY git checkout -> uses that checkout as-is, whatever
REM    repository it belongs to. No path in this file is hard-coded. (It is the
REM    script's own folder that counts, not the caller's current directory.)
REM  * Saved anywhere else (e.g. Downloads) -> clones a fresh copy into
REM    %USERPROFILE%\Snippy.
REM
REM  REQUIREMENTS ON A BARE MACHINE
REM  ------------------------------
REM  * Windows 10 1809+ / Windows 11 and an internet connection. Nothing else.
REM  * winget is used for git and Node.js when it is there; those installs may raise
REM    a UAC prompt. Without winget, or when its install fails or is declined, the
REM    official portable builds are downloaded, checked against their published
REM    SHA-256 and unpacked under %LOCALAPPDATA%\Programs, with no admin rights.
REM  * The repo is public, so cloning needs no credentials.
REM  * Claude Code will ask you to sign in on first run -- that cannot be baked in.
REM
REM  CUSTOMISING THE MODEL
REM  ---------------------
REM      setx CLAUDE_MODEL "claude-sonnet-5-6"
REM  (default below is "sonnet", a moving alias Claude Code resolves to the newest
REM   Sonnet release at launch -- today Sonnet 5.6 -- so this script does not go stale
REM   when a better model ships. Set CLAUDE_MODEL to pin an exact id instead.)
REM
REM  IMPLEMENTATION NOTE
REM  -------------------
REM  Batch has no exceptions, so every fatal condition sets ERRMSG and jumps to the
REM  ":die" handler at the bottom, which prints the message, keeps the window open
REM  (so a double-click user can read it), and exits with code 1.
REM =============================================================================


REM -----------------------------------------------------------------------------
REM  Configuration
REM -----------------------------------------------------------------------------
if not defined CLAUDE_MODEL set "CLAUDE_MODEL=sonnet"
set "REPO_URL=https://github.com/StewartScottRogers/Snippy.git"
set "DEFAULT_REPO_DIR=%USERPROFILE%\Snippy"
REM  The herdr workspace Claude always opens in. Step 7 reuses the workspace with
REM  this label, or creates it when none exists yet.
set "HERDR_WORKSPACE_LABEL=Snippy"

REM  Decide which checkout to use. %~dp0 is the folder this script lives in (with a
REM  trailing backslash, which we strip so the path quotes cleanly later). If that
REM  folder is any git checkout we use it in place -- nothing here is tied to one
REM  project -- otherwise we fall back to the clone location and clone in step 5.
set "SELF_DIR=%~dp0"
if "%SELF_DIR:~-1%"=="\" set "SELF_DIR=%SELF_DIR:~0,-1%"
set "REPO_DIR=%DEFAULT_REPO_DIR%"
if exist "%SELF_DIR%\.git" set "REPO_DIR=%SELF_DIR%"

REM  winget is the first choice for installing git and Node.js. Locate it once; a
REM  blank WINGET means "not available", and the portable downloads are used instead.
set "WINGET="
where winget >nul 2>nul && set "WINGET=winget"


REM -----------------------------------------------------------------------------
REM  [1/7]  Ensure git  (needed to clone the repo)
REM -----------------------------------------------------------------------------
REM  Look on PATH, extended with git's default install folder and the portable one
REM  (a fresh install does not update THIS session's PATH). Only if that misses do we
REM  install it: through winget, then, if git is still missing, as a portable copy.
echo [1/7] Checking for git ...
set "GIT="
set "PATH=%PATH%;%ProgramFiles%\Git\cmd;%LOCALAPPDATA%\Programs\Git\cmd"
where git >nul 2>nul && set "GIT=git"
if defined GIT goto :git_ready

if not defined WINGET goto :git_portable
echo       git not found - installing via winget ...
winget install -e --id Git.Git --silent --accept-package-agreements --accept-source-agreements
where git >nul 2>nul && set "GIT=git"
if defined GIT goto :git_ready

:git_portable
echo       downloading portable git from GitHub ...
call :portable git
where git >nul 2>nul && set "GIT=git"
if not defined GIT (
    set "ERRMSG=git could not be downloaded or installed. Check your network connection and the messages above, then retry."
    goto :die
)

:git_ready


REM -----------------------------------------------------------------------------
REM  [2/7]  Ensure Node.js / npm  (needed to install Claude Code), then update it
REM -----------------------------------------------------------------------------
REM  An installed Node.js wins. Without one, winget installs it; if that is not
REM  possible, a portable copy is downloaded. Once a portable copy exists, later runs
REM  go straight to it, and :portable moves it to the newest LTS (offline, the copy
REM  already there is used).
echo [2/7] Checking for Node.js / npm ...
set "NPM="
set "NODE_PORTABLE="
set "PATH=%PATH%;%ProgramFiles%\nodejs"
where npm >nul 2>nul && set "NPM=npm"
if defined NPM goto :node_ready
if exist "%LOCALAPPDATA%\Programs\nodejs-portable\" goto :node_portable
if not defined WINGET goto :node_portable

echo       Node.js not found - installing via winget ...
winget install -e --id OpenJS.NodeJS.LTS --silent --accept-package-agreements --accept-source-agreements
where npm >nul 2>nul && set "NPM=npm"
if defined NPM goto :node_ready

:node_portable
echo       getting portable Node.js LTS from nodejs.org ...
call :portable node
if defined PORTABLE_DIR set "PATH=%PORTABLE_DIR%;%PATH%"
where npm >nul 2>nul && set "NPM=npm"
if not defined NPM (
    set "ERRMSG=Node.js could not be downloaded or installed. Check your network connection and the messages above, then retry."
    goto :die
)
set "NODE_PORTABLE=1"

:node_ready
REM  Put npm's global folder on THIS session's PATH: claude, brv and asciidoctor are
REM  commands there. npm names the folder itself, so a custom prefix works too.
set "NPM_GLOBAL="
for /f "usebackq delims=" %%P in (`npm prefix -g 2^>nul`) do set "NPM_GLOBAL=%%P"
if not defined NPM_GLOBAL set "NPM_GLOBAL=%APPDATA%\npm"
set "PATH=%PATH%;%NPM_GLOBAL%"
if defined NODE_PORTABLE (
    echo       using portable Node.js in "%PORTABLE_DIR%"
    goto :node_done
)

REM  Update Node.js when nodejs.org lists a newer LTS than the installed version.
REM  Best-effort: offline, declined or failed, the launch proceeds on the installed
REM  version. A version newer than the LTS is never downgraded, and a Node that does
REM  not live in %ProgramFiles%\nodejs (nvm, fnm, ...) is left to its own manager.
set "NODE_EXE=%ProgramFiles%\nodejs\node.exe"
set "NODE_FIRST="
for /f "delims=" %%P in ('node -p "process.execPath" 2^>nul') do set "NODE_FIRST=%%P"
if /I not "%NODE_FIRST%"=="%NODE_EXE%" (
    echo       Node.js is managed outside the standard install - not updating it
    goto :node_done
)
echo       checking for a newer Node.js LTS ...
set "NODE_HAVE="
set "NODE_LATEST="
for /f "delims=" %%V in ('node -p "process.versions.node" 2^>nul') do set "NODE_HAVE=%%V"
REM  Prints the newest LTS version if it is newer, "current" if not, or nothing when
REM  nodejs.org cannot be reached.
for /f "usebackq delims=" %%V in (`node -e "const q = require('https').get('https://nodejs.org/dist/index.json', r => { let s = ''; r.on('data', d => s += d); r.on('end', () => { try { const l = JSON.parse(s).find(x => x.lts).version.slice(1), a = l.split('.'), b = process.versions.node.split('.'); console.log((a[0] - b[0] || a[1] - b[1] || a[2] - b[2]) > 0 ? l : 'current') } catch (e) {} }) }); q.setTimeout(10000, () => q.destroy()); q.on('error', () => {})" 2^>nul`) do set "NODE_LATEST=%%V"
if not defined NODE_LATEST (
    echo       could not check nodejs.org - keeping Node.js %NODE_HAVE%
    goto :node_done
)
if "%NODE_LATEST%"=="current" (
    echo       Node.js %NODE_HAVE% is up to date
    goto :node_done
)
if not defined WINGET (
    echo       warning: Node.js %NODE_LATEST% is available, but winget is not; keeping %NODE_HAVE%
    goto :node_done
)

REM  The installer replaces node.exe, so it can close programs running on it (MCP
REM  servers of other Claude sessions, dev servers). Ask first when there are any;
REM  no answer within 20 seconds, or no console to ask on, means "not now".
set "NODE_BUSY=0"
for /f "usebackq delims=" %%N in (`powershell -NoProfile -Command "@(Get-Process node -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $env:NODE_EXE }).Count"`) do set "NODE_BUSY=%%N"
if "%NODE_BUSY%"=="0" goto :node_update
echo       Node.js %NODE_LATEST% is available (installed: %NODE_HAVE%), but %NODE_BUSY% running
echo       node.exe process(es) may be closed by the update.
choice /C YN /T 20 /D N /M "      Update Node.js now"
if "%ERRORLEVEL%"=="1" goto :node_update
echo       keeping Node.js %NODE_HAVE% for now
goto :node_done

:node_update
echo       updating Node.js %NODE_HAVE% to %NODE_LATEST% via winget ...
winget install -e --id OpenJS.NodeJS.LTS --silent --accept-package-agreements --accept-source-agreements
set "NODE_NOW="
for /f "delims=" %%V in ('node -p "process.versions.node" 2^>nul') do set "NODE_NOW=%%V"
if not defined NODE_NOW (
    set "ERRMSG=Node.js no longer runs after the update. Reinstall Node.js LTS from nodejs.org, then retry."
    goto :die
)
if "%NODE_NOW%"=="%NODE_HAVE%" (
    echo       warning: Node.js was not updated; continuing with %NODE_HAVE%
) else (
    echo       Node.js is now %NODE_NOW%
)

:node_done


REM -----------------------------------------------------------------------------
REM  [3/7]  Ensure Claude Code  (npm global package), then update it
REM -----------------------------------------------------------------------------
REM  Missing  -> install. Present -> best-effort update (an offline failure is
REM  swallowed so the launch still proceeds on the version already installed).
echo [3/7] Checking for Claude Code ...
where claude >nul 2>nul
if not errorlevel 1 goto :claude_update

echo       installing Claude Code via npm ...
call :npm_install @anthropic-ai/claude-code
call claude --version >nul 2>nul
if errorlevel 1 (
    set "ERRMSG=npm could not install a working Claude Code. Check your network connection and npm's output above, then retry."
    goto :die
)
goto :claude_ready

:claude_update
echo       updating Claude Code ...
call claude update 2>nul

:claude_ready

REM  ByteRover (npm byterover-cli, command "brv") gives Claude a persistent memory
REM  through its MCP server, "brv mcp". It replaces the older @byterover/cipher
REM  server. :npm_library installs it when missing and updates it only when npm has a
REM  newer release: reinstalling while a "brv mcp" is running can fail half-way on
REM  locked files, so it is not reinstalled on every launch. Then make Claude Code's
REM  user-scope MCP list name "byterover" as "cmd /c brv mcp" -- the same entry the
REM  Snip launcher writes, so the two never overwrite each other -- and drop any
REM  "cipher" entry left from before. Node, not PowerShell, reads ~/.claude.json for
REM  the check (Windows PowerShell's ConvertFrom-Json rejects its keys that differ
REM  only in case), and the entries are rewritten only when they differ. ByteRover
REM  asks you to sign in ("brv login") on first use -- that cannot be baked in.
call :npm_library byterover-cli
if errorlevel 1 goto :brv_ready
node -e "let m = {}; try { m = require(process.env.USERPROFILE + '/.claude.json').mcpServers || {} } catch (e) {} const s = m.byterover; process.exit(!m.cipher && s && s.command === 'cmd' && JSON.stringify(s.args) === JSON.stringify(['/c', 'brv', 'mcp']) ? 0 : 1)"
if not errorlevel 1 (
    echo       ByteRover MCP server already registered
    goto :brv_ready
)
echo       registering the ByteRover MCP server with Claude Code ...
call claude mcp remove cipher -s user >nul 2>nul
call claude mcp remove byterover -s user >nul 2>nul
call claude mcp add -s user byterover -- cmd /c brv mcp

:brv_ready


REM -----------------------------------------------------------------------------
REM  [4/7]  Ensure herdr, update it, and install its Claude integration hook
REM -----------------------------------------------------------------------------
REM  Locate herdr on PATH first, then at its default install location. If missing,
REM  run the official Windows installer (a PowerShell script that drops versioned
REM  binaries under %USERPROFILE%\.herdr and points %LOCALAPPDATA%\Programs\Herdr\
REM  bin at the current one), then probe the known path again.
echo [4/7] Checking for herdr ...
set "HERDR="
where herdr >nul 2>nul && set "HERDR=herdr"
if not defined HERDR if exist "%LOCALAPPDATA%\Programs\Herdr\bin\herdr.exe" set "HERDR=%LOCALAPPDATA%\Programs\Herdr\bin\herdr.exe"
if defined HERDR goto :herdr_ready

echo       herdr not found - installing ...
powershell -ExecutionPolicy Bypass -NoProfile -Command "irm https://herdr.dev/install.ps1 | iex"
where herdr >nul 2>nul && set "HERDR=herdr"
if not defined HERDR if exist "%LOCALAPPDATA%\Programs\Herdr\bin\herdr.exe" set "HERDR=%LOCALAPPDATA%\Programs\Herdr\bin\herdr.exe"

:herdr_ready
if not defined HERDR (
    set "ERRMSG=herdr could not be installed or located. Install it from herdr.dev, or add its bin directory to PATH, then retry."
    goto :die
)

REM  Keep herdr current (best-effort; ignore failures on an offline/pinned box).
echo       updating herdr ...
"%HERDR%" update 2>nul

REM  Guarantee both native integration hooks are installed -- "claude" so the pane
REM  reports Claude's state in the sidebar, and "copilot" alongside it. Each is
REM  ensured idempotently: we install unless `integration status` EXPLICITLY reports
REM  that hook as already installed, so any uncertainty (unreadable status, changed
REM  wording) errs on the side of running the install rather than skipping it. An
REM  already-installed hook that status confirms is left untouched (no needless churn).
call :ensure_integration claude
call :ensure_integration copilot


REM -----------------------------------------------------------------------------
REM  [5/7]  Clone or update the repo  (skipped when using an in-place checkout)
REM -----------------------------------------------------------------------------
REM  We only touch the DEFAULT clone location. If REPO_DIR points at a checkout the
REM  script was launched from, we leave that working tree strictly alone.
echo [5/7] Preparing the repository ...
if /I not "%REPO_DIR%"=="%DEFAULT_REPO_DIR%" goto :repo_ready

if exist "%REPO_DIR%\.git" (
    echo       updating existing checkout ...
    "%GIT%" -C "%REPO_DIR%" pull --ff-only
) else (
    echo       cloning into "%REPO_DIR%" ...
    "%GIT%" clone "%REPO_URL%" "%REPO_DIR%"
    if errorlevel 1 (
        set "ERRMSG=could not clone %REPO_URL%. Check your network connection and retry."
        goto :die
    )
)

:repo_ready
if not exist "%REPO_DIR%\.git" (
    set "ERRMSG=no repo checkout found at %REPO_DIR%."
    goto :die
)

REM  List the messages from the linked repositories (Messages\README.md). This never stops the launch.
REM  Delayed expansion is off for it, because it would swallow the "!" that makes git run its own shell.
setlocal DisableDelayedExpansion
if exist "%REPO_DIR%\Messages\messages.sh" "%GIT%" -C "%REPO_DIR%" -c "alias.messages=!sh Messages/messages.sh" messages check
endlocal

REM  The Node.js libraries the book build uses (Book\build\README.md): asciidoctor
REM  renders the book; playwright, with its Chromium, makes the cover PNG and the pitch
REM  PDF. They are installed globally so the checkout stays untouched, and NODE_PATH
REM  lets the build's require('playwright') find them. Best-effort: Claude works
REM  without them. Skipped when the checkout is some other repository.
if not exist "%REPO_DIR%\Book\build\site.py" goto :libraries_ready
echo       checking the book's Node.js libraries ...
if defined NODE_PATH (set "NODE_PATH=%NPM_GLOBAL%\node_modules;%NODE_PATH%") else (set "NODE_PATH=%NPM_GLOBAL%\node_modules")
call :npm_library asciidoctor
call :npm_library playwright
if errorlevel 1 goto :libraries_ready
REM  Downloads only when this playwright's Chromium is not there yet.
call "%NPM_GLOBAL%\playwright.cmd" install chromium
if errorlevel 1 echo       warning: playwright's Chromium could not be downloaded; continuing without it
:libraries_ready


REM -----------------------------------------------------------------------------
REM  [6/7]  Ensure a COMPATIBLE herdr server is running to host the pane
REM -----------------------------------------------------------------------------
REM  A server from an older herdr build still answers "status: running" but also
REM  "private_protocol_compatible: no" (its wire protocol is older than this
REM  client's). Every pane/agent API call against such a server fails with
REM  protocol_mismatch, so we treat "running but not compatible" as not-ready: stop
REM  it here, then fall through to start a fresh one on the current build.
REM
REM  We match private_protocol_compatible specifically, NOT a bare "compatible: yes".
REM  findstr /C: is a substring match and the status output also carries an
REM  "endpoint_compatible:" line, so a bare pattern would match that instead and a
REM  server with a stale private protocol would sail through the check.
echo [6/7] Ensuring a herdr server is running ...
set "SRV_RUNNING="
set "SRV_COMPAT="
"%HERDR%" status server 2>nul | findstr /I /C:"status: running" >nul && set "SRV_RUNNING=1"
"%HERDR%" status server 2>nul | findstr /I /C:"private_protocol_compatible: yes" >nul && set "SRV_COMPAT=1"
if defined SRV_RUNNING if defined SRV_COMPAT goto :server_ready

if defined SRV_RUNNING if not defined SRV_COMPAT (
    echo       restarting outdated herdr server ^(protocol mismatch^) ...
    "%HERDR%" server stop >nul 2>nul
)

echo       starting a herdr session ...
start "herdr" "%HERDR%"
set "STARTED_HERDR=1"

REM  Wait (up to ~20s) for the server to accept API calls. "Ready" means both the
REM  server reports running AND `pane list` returns a pane, i.e. the session is
REM  fully up rather than merely mid-boot.
for /l %%i in (1,1,20) do (
    "%HERDR%" status server 2>nul | findstr /I /C:"status: running" >nul
    if not errorlevel 1 (
        "%HERDR%" pane list 2>nul | findstr /I /C:"pane_id" >nul
        if not errorlevel 1 goto :server_ready
    )
    REM  ping, not timeout: timeout aborts instantly when stdin is redirected,
    REM  which would burn all 20 tries in well under a second.
    ping -n 2 127.0.0.1 >nul
)
set "ERRMSG=herdr did not become ready in time."
goto :die


REM -----------------------------------------------------------------------------
REM  [7/7]  Launch Claude as a tracked pane inside herdr
REM -----------------------------------------------------------------------------
:server_ready
echo [7/7] Launching Claude in herdr ...

REM  Choose a friendly, incrementing tab label ("Claude", "Claude 2", ...) by
REM  counting the claude agents herdr already tracks. The agent itself is
REM  identified by detection (herdr's integration hook), not by this label, so the
REM  label is display-only. PowerShell parses herdr's JSON API output for the count.
REM  Every value handed to PowerShell here and below is read from the environment
REM  ($env:HERDR, $env:REPO_DIR, ...) rather than pasted into a quoted string, so a
REM  path or label containing an apostrophe cannot end the string early.
set "CLAUDE_COUNT=0"
for /f "usebackq delims=" %%N in (`powershell -NoProfile -Command "@((& $env:HERDR agent list | ConvertFrom-Json).result.agents | Where-Object { $_.agent -eq 'claude' }).Count"`) do set "CLAUDE_COUNT=%%N"
set /a LABEL_N=CLAUDE_COUNT+1
REM  Put the containing folder's name in the tab caption so Claude tabs opened on
REM  different checkouts/folders are easy to tell apart. %%~nxI is the last path
REM  component of REPO_DIR (the tab's --cwd), i.e. the folder name.
for %%I in ("%REPO_DIR%") do set "REPO_NAME=%%~nxI"
if "%LABEL_N%"=="1" (set "AGENT_LABEL=Claude - %REPO_NAME%") else (set "AGENT_LABEL=Claude %LABEL_N% - %REPO_NAME%")

REM  Create the pane that will host Claude. Newer herdr (protocol 17+) redesigned
REM  the launch flow: `agent start` now attaches to an EXISTING pane by id, and the
REM  cwd/env options moved onto pane/tab creation. So we create a labelled tab
REM  anchored to the repo (with CLAUDE_MODEL forwarded into its environment) and
REM  read the new pane's id out of the JSON response.
REM
REM  The tab always goes into the workspace labelled HERDR_WORKSPACE_LABEL
REM  ("Snippy"), never into whichever workspace happens to be focused. If that
REM  workspace does not exist yet it is created, and its own first tab hosts
REM  Claude (renamed to the agent label) so no empty tab is left behind. Either
REM  way the workspace is then focused so Claude is on screen.
REM
REM  PATH and NODE_PATH are forwarded as well: a herdr server that was already
REM  running does not know the folders this run added, so claude, node and the
REM  libraries would not be found in the pane. (Quotes are dropped from PATH: they
REM  would break the argument.)
set "PANE_ID="
for /f "usebackq delims=" %%P in (`powershell -NoProfile -Command "$e = '--env', ('CLAUDE_MODEL=' + $env:CLAUDE_MODEL), '--env', ('PATH=' + $env:PATH.Replace([string][char]34, '').TrimEnd('\')), '--env', ('NODE_PATH=' + $env:NODE_PATH); $ws = @((& $env:HERDR workspace list | ConvertFrom-Json).result.workspaces | Where-Object { $_.label -eq $env:HERDR_WORKSPACE_LABEL })[0]; if ($ws) { $r = (& $env:HERDR tab create --workspace $ws.workspace_id --cwd $env:REPO_DIR @e --label $env:AGENT_LABEL --focus | ConvertFrom-Json).result } else { $r = (& $env:HERDR workspace create --cwd $env:REPO_DIR @e --label $env:HERDR_WORKSPACE_LABEL --focus | ConvertFrom-Json).result; & $env:HERDR tab rename $r.tab.tab_id $env:AGENT_LABEL | Out-Null }; & $env:HERDR workspace focus $r.root_pane.workspace_id | Out-Null; $r.root_pane.pane_id"`) do set "PANE_ID=%%P"
if not defined PANE_ID (
    set "ERRMSG=herdr could not create a pane for Claude."
    goto :die
)

REM  Start Claude by TYPING its command into the pane's shell. We deliberately do
REM  not use `agent start --kind claude`: on Windows that spawns the agent via
REM  PowerShell's Start-Process, which cannot execute the npm `claude.cmd` shim
REM  ("%1 is not a valid Win32 application"). Typing the command runs Claude through
REM  the shell exactly as a human would, and herdr's integration hook then detects
REM  it and tracks the pane. These are the flags the old RunClaude.cmd used, now
REM  inlined so no companion file is needed.
REM
REM  wait-output first blocks until the pane's shell prints a prompt (a ">"), so we
REM  do not fire keystrokes into a shell that has not finished starting.
"%HERDR%" pane wait-output "%PANE_ID%" --match ">" --timeout 15000 >nul 2>nul
REM  `pane run` sends the text and Enter in one call, so a single errorlevel check
REM  covers the whole launch (send-text + send-keys left send-text unchecked).
"%HERDR%" pane run "%PANE_ID%" "claude --model %CLAUDE_MODEL% --dangerously-skip-permissions --verbose"
if errorlevel 1 (
    set "ERRMSG=herdr could not launch Claude in the pane."
    goto :die
)


REM -----------------------------------------------------------------------------
REM  Done -- attach this console to the herd, unless we opened a new window for it
REM -----------------------------------------------------------------------------
REM  If we started the server ourselves it came up in its own new window, so there
REM  is nothing to attach here -- just point the user at that window and exit. If a
REM  server was already running, we attach this console to it so Claude is right in
REM  front of the user (detach later with the herdr prefix, Ctrl+B then d).
REM  The label is echoed outside any ( ) block: a folder name containing ")" would
REM  otherwise close the block early.
if not defined STARTED_HERDR goto :attach
echo.
echo %AGENT_LABEL% is running in the new herdr window - switch to it.
endlocal
exit /b 0

:attach
echo.
echo Attaching to the herd ^(detach with the herdr prefix, Ctrl+B then d^) ...
"%HERDR%"
endlocal
exit /b 0


REM -----------------------------------------------------------------------------
REM  Fatal-error handler (reached only via "goto :die" with ERRMSG set)
REM -----------------------------------------------------------------------------
:die
echo.
echo ERROR: %ERRMSG%
echo.
pause
endlocal
exit /b 1


REM -----------------------------------------------------------------------------
REM  :ensure_integration <name>  --  guarantee `herdr integration install <name>`
REM  has run. Skips the install ONLY when `integration status` explicitly reports
REM  that hook as present; every other outcome (not installed, unknown, unreadable
REM  status) falls through to the install, which herdr treats as idempotent.
REM
REM  herdr words a present hook as "<name>: current (vN)" and only says "installed"
REM  in older builds, so we accept BOTH spellings -- findstr treats several /C:
REM  patterns as an OR. Each regex is "<name>:" + optional spaces + the word, so the
REM  "<name>: not installed" line does NOT satisfy it (the "not" breaks the match).
REM -----------------------------------------------------------------------------
:ensure_integration
"%HERDR%" integration status 2>nul | findstr /I /R /C:"%~1: *current" /C:"%~1: *installed" >nul
if not errorlevel 1 (
    echo       herdr %~1 integration already installed
    goto :eof
)
echo       installing herdr %~1 integration hook ...
"%HERDR%" integration install %~1
goto :eof


REM -----------------------------------------------------------------------------
REM  :npm_library <package>  --  install a global npm package when it is missing, or
REM  update it when npm has a newer release. Offline, the installed copy is kept.
REM  Returns errorlevel 1 only when the package is not there afterwards.
REM -----------------------------------------------------------------------------
:npm_library
set "LIB_JSON=%NPM_GLOBAL%\node_modules\%~1\package.json"
set "LIB_HAVE="
set "LIB_LATEST="
if not exist "%LIB_JSON%" goto :npm_library_install
for /f "usebackq delims=" %%V in (`node -p "require(process.env.LIB_JSON).version" 2^>nul`) do set "LIB_HAVE=%%V"
for /f "usebackq delims=" %%V in (`npm view %~1 version --fetch-retries=0 --fetch-timeout=10000 2^>nul`) do set "LIB_LATEST=%%V"
if not defined LIB_LATEST (
    echo       could not check npm for %~1 - keeping %LIB_HAVE%
    exit /b 0
)
if "%LIB_HAVE%"=="%LIB_LATEST%" (
    echo       %~1 %LIB_HAVE% is up to date
    exit /b 0
)
:npm_library_install
echo       installing the newest %~1 ...
call :npm_install %~1
if errorlevel 1 echo       warning: npm could not install %~1; see its output above
if exist "%LIB_JSON%" exit /b 0
exit /b 1


REM -----------------------------------------------------------------------------
REM  :npm_install <package>  --  npm install -g, allowing that package's own install
REM  script (Claude Code's puts its native program in place), which npm's
REM  install-script policy may otherwise hold back.
REM -----------------------------------------------------------------------------
:npm_install
call npm install -g %~1@latest --allow-scripts=%~1 --no-fund --no-audit --loglevel=error
exit /b %ERRORLEVEL%


REM -----------------------------------------------------------------------------
REM  :portable git^|node  --  download the official portable build and set PORTABLE_DIR
REM  to its folder (empty on failure). The work is done by the PowerShell below the
REM  last line of batch code. PSModulePath is cleared for it because a value
REM  inherited from PowerShell 7 can stop Windows PowerShell loading its modules.
REM -----------------------------------------------------------------------------
:portable
set "PORTABLE_TOOL=%~1"
set "PORTABLE_DIR="
for /f "usebackq delims=" %%D in (`set "PSModulePath=" ^& powershell -NoProfile -ExecutionPolicy Bypass -Command "iex ([IO.File]::ReadAllText($env:SELF) -split '(?m)^#PORTABLE-TOOLS#\r?$')[1]"`) do set "PORTABLE_DIR=%%D"
goto :eof


REM  Batch never runs past this point; the rest of the file is PowerShell.
#PORTABLE-TOOLS#
# Prints the tool's folder and nothing else on stdout; messages go to stderr.
$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
$programs = Join-Path $env:LOCALAPPDATA 'Programs'
$work = Join-Path $programs ('download-' + [Guid]::NewGuid().ToString('N'))
$isArm = 'ARM64' -in $env:PROCESSOR_ARCHITECTURE, $env:PROCESSOR_ARCHITEW6432
$web = New-Object Net.WebClient

function Write-Note($text) { [Console]::Error.WriteLine('      ' + $text) }

function Get-Text($url) {
    $web.Headers['User-Agent'] = 'powershell'   # GitHub's API refuses requests without one
    $web.DownloadString($url)
}

function Save-Verified($url, $file, $sha256) {
    if ($sha256 -notmatch '^[0-9a-fA-F]{64}$') { throw "no SHA-256 is published for $url" }
    New-Item -ItemType Directory -Force $work | Out-Null
    $path = Join-Path $work $file
    $web.DownloadFile($url, $path)
    $stream = [IO.File]::OpenRead($path)
    try { $hash = [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($stream)).Replace('-', '') }
    finally { $stream.Dispose() }
    if ($hash -ne $sha256) { throw "$file does not match its published SHA-256" }
    $path
}

function Install-Git {
    $target = Join-Path $programs 'Git'
    $release = Get-Text 'https://api.github.com/repos/git-for-windows/git/releases/latest' | ConvertFrom-Json
    $suffix = if ($isArm) { 'arm64' } else { '64-bit' }
    # PortableGit, not MinGit: it includes the Git Bash that Claude Code uses.
    $asset = @($release.assets | Where-Object { $_.name -like "PortableGit-*-$suffix.7z.exe" })[0]
    $file = Save-Verified $asset.browser_download_url $asset.name ($asset.digest -replace '^sha256:')
    $unpacked = Join-Path $work 'Git'
    Start-Process $file -ArgumentList '-y', "-o`"$unpacked`"" -Wait -WindowStyle Hidden
    if (-not (Test-Path "$unpacked\cmd\git.exe")) { throw 'portable git did not unpack' }
    Move-Item $unpacked $target
    $target
}

function Install-Node {
    $base = Join-Path $programs 'nodejs-portable'
    $have = @(Get-ChildItem $base -Directory -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -match '^node-v[\d.]+-win' } |
        Sort-Object { [version]($_.Name -replace '^node-v([\d.]+)-.*', '$1') } -Descending)
    try {
        $releases = Get-Text 'https://nodejs.org/dist/index.json' | ConvertFrom-Json
        $version = @($releases | Where-Object { $_.lts })[0].version
        $arch = if ($isArm) { 'arm64' } else { 'x64' }
        $name = "node-$version-win-$arch"
        $target = Join-Path $base $name
        if (Test-Path $target) { return $target }
        $sums = Get-Text "https://nodejs.org/dist/$version/SHASUMS256.txt"
        $sha256 = [regex]::Match($sums, "(?m)^([0-9a-f]{64})\s+$([regex]::Escape($name))\.zip\r?$").Groups[1].Value
        $file = Save-Verified "https://nodejs.org/dist/$version/$name.zip" "$name.zip" $sha256
        # Windows' own tar: .NET's unzip stops at paths over 260 characters.
        & "$env:SystemRoot\System32\tar.exe" -xf $file -C $work
        if ($LASTEXITCODE) { throw "$name.zip did not unpack" }
        # As the Node.js installer does: global packages live outside this folder, so they survive updates.
        [IO.File]::WriteAllText("$work\$name\node_modules\npm\npmrc", 'prefix=${APPDATA}\npm')
        New-Item -ItemType Directory -Force $base, (Join-Path $env:APPDATA 'npm') | Out-Null
        Move-Item "$work\$name" $target
        $target
    }
    catch {
        if (-not $have) { throw }
        Write-Note "could not get the newest Node.js ($($_.Exception.Message)); using the copy already here"
        $have[0].FullName
    }
}

try { if ($env:PORTABLE_TOOL -eq 'git') { Install-Git } else { Install-Node } }
catch { Write-Note "error: $($_.Exception.Message)" }
finally { if (Test-Path $work) { Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue } }
