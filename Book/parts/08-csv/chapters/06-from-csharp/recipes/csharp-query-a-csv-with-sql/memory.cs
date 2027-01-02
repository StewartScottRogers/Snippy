// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
string table = "item,price\nink,3\npaper,2\n";
SnipResult result = await snip.RunAsync(["csv", "csvsql", "--query", "select count(*) as n from stdin"], table);

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
Console.Error.Write(result.StandardError);
return result.ExitCode;
