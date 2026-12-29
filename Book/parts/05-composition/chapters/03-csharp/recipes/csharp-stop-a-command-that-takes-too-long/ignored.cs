// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
CancellationToken alreadyCancelled = new(canceled: true);

SnipResult result = await snip.RunAsync(["csv", "csvcut", "-c", "item"], "item,price\nink,3\n", alreadyCancelled);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
return result.ExitCode;
