// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// The same merge without -c.
SnipResult result = await snip.RunAsync(["json", "-S", "-s", ".[0] * .[1]", "defaults.json", args[0]]);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
return result.ExitCode;
