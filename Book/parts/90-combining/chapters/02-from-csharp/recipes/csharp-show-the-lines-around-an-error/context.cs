// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// -m 1 stops at the first match; -n puts its line number first.
SnipResult found = await snip.RunAsync(["search", "-n", "-m", "1", "--", args[0], "app.log"]);
if (found.ExitCode != 0)
{
    Console.Error.Write(found.StandardError);
    return found.ExitCode;
}

int line = int.Parse(found.StandardOutput.Split(':')[0]);
string range = $"{Math.Max(1, line - 1)}:{line + 1}";

SnipResult result = await snip.RunAsync(["view", "-n", "-r", range, "app.log"]);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
Console.Error.Write(result.StandardError);
return result.ExitCode;
