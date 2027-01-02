// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
string choices = "pineapple\nbanana\napple\ngrape\nGrapefruit\n";

// Without --no-extended, marks in what was typed are operators.
SnipResult result = await snip.RunAsync(["fuzzy", "-f", args[0]], choices);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
return result.ExitCode;
