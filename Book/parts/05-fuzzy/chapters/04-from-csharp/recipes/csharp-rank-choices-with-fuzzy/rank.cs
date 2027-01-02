// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
string[] choices = ["pineapple", "banana", "apple", "grape", "Grapefruit"];
string oneChoicePerLine = string.Join('\n', choices) + "\n";

// --no-extended: every character typed is a letter to find, never a search operator.
SnipResult result = await snip.RunAsync(["fuzzy", "--no-extended", "-f", args[0]], oneChoicePerLine);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
Console.Error.Write(result.StandardError);
return result.ExitCode;
