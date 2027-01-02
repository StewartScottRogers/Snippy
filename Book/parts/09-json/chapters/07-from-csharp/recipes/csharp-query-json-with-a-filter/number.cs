// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// args[0] is --arg or --argjson.
SnipResult result = await snip.RunAsync(["json", args[0], "least", "15", ".[] | select(.total == $least) | .who", "orders.json"]);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
return result.ExitCode;
