// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["list", "-T", args[0]]);

// What an encoding without the branch characters makes of the tree.
System.Text.Encoding latin = System.Text.Encoding.Latin1;
Console.Write(latin.GetString(latin.GetBytes(result.StandardOutput)).ReplaceLineEndings("\n"));
return result.ExitCode;
