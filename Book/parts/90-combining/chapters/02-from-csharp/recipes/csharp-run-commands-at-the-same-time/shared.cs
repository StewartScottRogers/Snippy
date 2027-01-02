// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
string[] words = ["error", "warn", "info", "fatal"];

// The answers one at a time.
List<SnipResult> alone = [];
foreach (string word in words)
{
    alone.Add(await snip.RunAsync(["search", "-c", word, args[0]]));
}

// Two hundred searches at once on the same client.
SnipResult[] together = await Task.WhenAll(Enumerable.Range(0, 200)
    .Select(number => Task.Run(() => snip.RunAsync(["search", "-c", words[number % 4], args[0]]))));

int same = together.Where((result, number) => result == alone[number % 4]).Count();
Console.WriteLine($"{same} of {together.Length} as one at a time");
return 0;
