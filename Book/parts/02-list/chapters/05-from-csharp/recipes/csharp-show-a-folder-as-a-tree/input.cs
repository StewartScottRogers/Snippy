// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
Console.OutputEncoding = System.Text.Encoding.UTF8;

// No path: the folder's name goes in as standard input.
SnipResult result = await snip.RunAsync(["list", "-T"], args[0] + "\n");

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
return result.ExitCode;
