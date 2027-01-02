// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// The tree's lines are drawn with characters outside ASCII.
Console.OutputEncoding = System.Text.Encoding.UTF8;

SnipResult result = await snip.RunAsync(["list", "-T", "-L", args[1], args[0]]);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
Console.Error.Write(result.StandardError);
return result.ExitCode;
