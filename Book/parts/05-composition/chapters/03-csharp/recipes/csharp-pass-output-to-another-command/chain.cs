// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult found = await snip.RunAsync(["find", "-e", "txt", "--", ".", args[1]]);
if (found.ExitCode != 0)
{
    Console.Error.Write(found.StandardError);
    return found.ExitCode;
}

// find promises no order, and fuzzy keeps the order it is given among equal matches.
IEnumerable<string> names = found.StandardOutput
    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
    .Order(StringComparer.Ordinal);
string oneNamePerLine = string.Concat(names.Select(name => name + "\n"));

// The output of one command is the standard input of the next.
SnipResult ranked = await snip.RunAsync(["fuzzy", "--no-extended", "-f", args[0]], oneNamePerLine);

Console.Write(ranked.StandardOutput.ReplaceLineEndings("\n"));
return ranked.ExitCode;
