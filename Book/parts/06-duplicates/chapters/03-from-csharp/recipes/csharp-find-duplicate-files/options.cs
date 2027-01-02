// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// The Solution's search with one more option, args[0]; headings and names, sorted.
SnipResult result = await snip.RunAsync(["duplicates", "-r", args[0], "-0", "-f", "%n", "--", args[1]]);

Console.WriteLine(string.Join(' ', result.StandardOutput.Split('\0', StringSplitOptions.RemoveEmptyEntries).Order(StringComparer.Ordinal)));
return result.ExitCode;
