// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
CancellationToken cancelled = new(canceled: true);

(string Name, string[] Arguments, string Input)[] calls =
[
    ("csv", ["csv", "csvcut", "-c", "item", "stock/a.csv"], ""),
    ("data", ["data", "--icsv", "--ocsv", "cat", "stock/a.csv"], ""),
    ("diff", ["diff", "stock/a.csv", "stock/a.csv"], ""),
    ("disk", ["disk", "-o", "-", "stock"], ""),
    ("duplicates", ["duplicates", "-r", "stock"], ""),
    ("find", ["find", ".", "stock"], ""),
    ("fuzzy", ["fuzzy", "-f", "ink"], "ink\n"),
    ("json", ["json", "-n", "1"], ""),
    ("list", ["list", "stock"], ""),
    ("search, files", ["search", "ink", "stock"], ""),
    ("search, input", ["search", "ink"], "ink\n"),
    ("view", ["view", "stock/a.csv"], ""),
];

foreach ((string name, string[] arguments, string input) in calls)
{
    try
    {
        SnipResult result = await snip.RunAsync(arguments, input, cancelled);
        Console.WriteLine($"{name}: ran, exit {result.ExitCode}");
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine($"{name}: stopped");
    }
}
