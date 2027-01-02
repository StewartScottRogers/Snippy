// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// Wrong on purpose: the text is pasted into the query.
string query = $"select region, total from sales where region = '{args[0]}'";
SnipResult result = await snip.RunAsync(["csv", "csvsql", "--query", query, "sales.csv"]);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
return result.ExitCode;
