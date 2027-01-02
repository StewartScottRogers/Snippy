// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["data", "--icsv", "--ojson", "stats1", "-a", "count,sum", "-f", "qty", "-g", "name", args[0]]);

Console.WriteLine($"exit {result.ExitCode}, {result.StandardError.Length} characters of warnings");
return result.ExitCode;
