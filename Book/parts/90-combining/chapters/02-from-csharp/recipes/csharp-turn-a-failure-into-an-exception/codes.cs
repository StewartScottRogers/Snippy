// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult search = await snip.RunAsync(["search", "TODO", args[0]]);
SnipResult find = await snip.RunAsync(["find", ".", args[0]]);

Console.WriteLine($"search {search.ExitCode}, find {find.ExitCode}");
return 0;
