# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Render the Gource film of the Snip and Snippy repositories, and its cover cuts.

The film tracks the source, so the book workflow renders it again on every publish; the copies in
images/ are what a local build uses when Gource is not at hand. Usage:

  python build/film.py [repos-folder] [into-folder]     (defaults: the folder this clone is in, and images/)

Needs Gource (0.51 or later) and ffmpeg on the PATH; on a machine with no display, run it under
xvfb-run. Writes three files into the folder:

  snippy-history.mp4         the whole film, 1280x720, for the site
  snippy-history-cover.mp4   a 20-second silent loop cut to the cover's film panel (1128x504)
  snippy-history-cover.jpg   one still of the panel, for the still covers (cover.svg, cover.png, the PDF)
"""
import pathlib
import shutil
import subprocess
import sys
import tempfile

import gource_log

BOOK = pathlib.Path(__file__).resolve().parent.parent

# The cover's film panel, in the cover's own units (images/cover.svg: the panel inside its sand border).
PANEL_WIDTH, PANEL_HEIGHT = 1128, 504
LOOP_SECONDS = 20
# A short history is slowed to fill about this long; a long one runs at no less than half a second a day.
FILM_SECONDS, LEAST_SECONDS_PER_DAY = 50, 0.5

GOURCE = ["-1280x720", "--auto-skip-seconds", "0.2", "--max-file-lag", "0.05",
          "--file-idle-time", "0", "--hide", "mouse,progress,filenames",
          "--title", "Snippy  ·  Snip + the cookbook, built commit by commit",
          "--date-format", "%d %B %Y",
          "--background-colour", "1C1A17", "--font-colour", "F3E6D0", "--highlight-colour", "2E8B8B",
          "--dir-colour", "B8A98F", "--bloom-intensity", "0.35", "--camera-mode", "overview",
          "--dir-name-depth", "1", "--font-size", "18", "--user-scale", "1.4",
          "--stop-at-end", "-r", "30", "-o", "-"]


def ffmpeg(*arguments):
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", *arguments], check=True)


def seconds_long(video):
    out = subprocess.run(["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0",
                          str(video)], capture_output=True, text=True, check=True).stdout
    return float(out.strip())


def seconds_per_day(log):
    """The pace that makes a film of about FILM_SECONDS from the days the log spans."""
    stamps = [int(line.split("|", 1)[0]) for line in log.read_text(encoding="utf-8").splitlines()]
    days = max(1.0, (stamps[-1] - stamps[0]) / 86400)
    return max(LEAST_SECONDS_PER_DAY, FILM_SECONDS / days)


def render_film(log, film):
    """Gource draws frames; ffmpeg turns them into an H.264 film that starts playing before it has all loaded."""
    # shutil.which finds gource.cmd too, the form Gource's Windows installer puts on the PATH.
    program = shutil.which("gource") or "gource"
    gource = subprocess.Popen([program, str(log), "--seconds-per-day", f"{seconds_per_day(log):.2f}", *GOURCE], stdout=subprocess.PIPE)
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-r", "30", "-f", "image2pipe", "-vcodec", "ppm",
                    "-i", "-", "-vcodec", "libx264", "-preset", "slow", "-pix_fmt", "yuv420p", "-crf", "24",
                    "-movflags", "+faststart", str(film)], stdin=gource.stdout, check=True)
    gource.stdout.close()
    if gource.wait():
        sys.exit("gource failed")


def write_cuts(film, into):
    """The cover's panel loop and the cover's still, all taken from the whole film.
    The loop is sped up to last LOOP_SECONDS however long the history grows."""
    speed = max(1.0, seconds_long(film) / LOOP_SECONDS)
    # The film is 16:9; the panel is wider, so the panel cut keeps the middle band, where the tree grows.
    panel = f"scale={PANEL_WIDTH}:-2,crop={PANEL_WIDTH}:{PANEL_HEIGHT}"
    ffmpeg("-i", str(film), "-vf", f"setpts=PTS/{speed:.3f},fps=24,{panel}", "-an", "-c:v", "libx264",
           "-preset", "slow", "-crf", "30", "-pix_fmt", "yuv420p", "-movflags", "+faststart",
           str(into / "snippy-history-cover.mp4"))
    # The still is taken near the end, when the tree is fullest but the last changes still flash.
    ffmpeg("-sseof", "-3", "-i", str(film), "-vf", panel, "-frames:v", "1", "-q:v", "4",
           str(into / "snippy-history-cover.jpg"))


def main():
    repos = sys.argv[1] if len(sys.argv) > 1 else str(BOOK.parent.parent)
    into = pathlib.Path(sys.argv[2]) if len(sys.argv) > 2 else BOOK / "images"
    into.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory() as work:
        log = pathlib.Path(work) / "all.log"
        print(gource_log.write_log(log, repos), "changes in the log")
        render_film(log, into / "snippy-history.mp4")
    write_cuts(into / "snippy-history.mp4", into)
    print(f"film: {seconds_long(into / 'snippy-history.mp4'):.0f} seconds, and its cuts, in {into}")


if __name__ == "__main__":
    main()
