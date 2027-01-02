// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["search", args[0], "notes.txt"]);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
Console.Error.Write(result.StandardError);
return result.ExitCode;
