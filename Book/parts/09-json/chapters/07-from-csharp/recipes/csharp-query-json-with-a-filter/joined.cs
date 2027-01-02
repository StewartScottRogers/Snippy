// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// Wrong on purpose: the value is pasted into the filter.
string filter = $".[] | select(.who == \"{args[0]}\") | .total";
SnipResult result = await snip.RunAsync(["json", filter, "orders.json"]);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
return result.ExitCode;
