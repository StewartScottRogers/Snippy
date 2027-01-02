// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// What csvclean itself writes; args[0] is the check and args[1] the file.
SnipResult result = await snip.RunAsync(["csv", "csvclean", args[0], args[1]]);

Console.Write(result.StandardError.ReplaceLineEndings("\n"));
return result.ExitCode;
