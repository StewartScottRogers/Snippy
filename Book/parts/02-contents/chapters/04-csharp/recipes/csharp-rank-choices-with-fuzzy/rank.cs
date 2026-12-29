// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
string[] choices = ["banana", "apple", "grape", "pineapple"];

SnipResult result = await snip.RunAsync(["fuzzy", "-f", args[0]], string.Join('\n', choices) + "\n");

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
return result.ExitCode;
