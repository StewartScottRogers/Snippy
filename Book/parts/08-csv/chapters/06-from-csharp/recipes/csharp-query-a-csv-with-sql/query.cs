// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// cast() keeps whole numbers whole.
const string Query = "select region, cast(sum(total) as integer) as total from sales group by region order by region";

SnipResult result = await snip.RunAsync(["csv", "csvsql", "--query", Query, args[0]]);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
Console.Error.Write(result.StandardError);
return result.ExitCode;
