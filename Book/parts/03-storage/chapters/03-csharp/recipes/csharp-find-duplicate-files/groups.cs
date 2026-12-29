// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// -f "%n" makes each group's heading the number of files in it; -0 ends every item with NUL.
SnipResult result = await snip.RunAsync(["duplicates", "-r", "-0", "-f", "%n", args[0]]);

string[] items = result.StandardOutput.Split('\0', StringSplitOptions.RemoveEmptyEntries);
var groups = new List<string>();
for (int next = 0; next < items.Length;)
{
    int count = int.Parse(items[next++]);
    IEnumerable<string> files = items.Skip(next).Take(count).Select(file => file.Replace('\\', '/'));
    groups.Add(string.Join(", ", files.Order(StringComparer.Ordinal)));
    next += count;
}

foreach (string group in groups.Order(StringComparer.Ordinal))
{
    Console.WriteLine(group);
}

return result.ExitCode;
