// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();

// "-" says to search the text passed in, even when that text is empty.
SnipResult result = await snip.RunAsync(["search", "-n", "TODO", "-"], args[0]);

Console.Write(result.StandardOutput);
return result.ExitCode;
