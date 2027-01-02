// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// The Solution's search for text files, without -t f, or with the option in args[0].
string[] option = args[0] == "" ? [] : [args[0]];
SnipResult result = await snip.RunAsync(["find", .. option, "-0", "-e", "txt", "--", ".", args[1]]);

foreach (string name in result.StandardOutput.Split('\0', StringSplitOptions.RemoveEmptyEntries).Order(StringComparer.Ordinal))
{
    Console.WriteLine($"[{name}]");
}

return result.ExitCode;
