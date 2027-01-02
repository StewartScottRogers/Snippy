// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
Task<SnipResult> search = snip.RunAsync(["search", "-c", "error", args[0]]);

// The task has ended before anything awaits it.
Console.WriteLine(search.IsCompleted);
