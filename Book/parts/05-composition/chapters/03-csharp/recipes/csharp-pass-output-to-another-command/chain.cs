// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult found = await snip.RunAsync(["find", "-e", "txt", ".", "docs"]);
if (found.ExitCode != 0)
{
    Console.Error.Write(found.StandardError);
    return found.ExitCode;
}

// The output of one command is the standard input of the next.
SnipResult ranked = await snip.RunAsync(["fuzzy", "-f", args[0]], found.StandardOutput);

Console.Write(ranked.StandardOutput.ReplaceLineEndings("\n"));
return ranked.ExitCode;
