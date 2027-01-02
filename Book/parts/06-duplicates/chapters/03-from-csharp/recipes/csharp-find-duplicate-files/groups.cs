// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// -f "%n" makes each group's heading the number of files in it; -0 ends every item with NUL.
SnipResult result = await snip.RunAsync(["duplicates", "-r", "-0", "-f", "%n", "--", args[0]]);
// A folder that cannot be read is reported here, and the exit code may still be 0.
Console.Error.Write(result.StandardError);

string[] items = result.StandardOutput.Split('\0', StringSplitOptions.RemoveEmptyEntries);
List<string> groups = [];
int next = 0;
while (next < items.Length)
{
    int fileCount = int.Parse(items[next]);
    IEnumerable<string> files = items
        .Skip(next + 1)
        .Take(fileCount)
        .Order(StringComparer.Ordinal);

    groups.Add(string.Join(", ", files));
    next += 1 + fileCount;
}

foreach (string group in groups.Order(StringComparer.Ordinal))
{
    Console.WriteLine(group);
}

return result.ExitCode;
