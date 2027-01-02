// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using System.Text.Json;
using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(
    ["data", "--icsv", "--ojson", "stats1", "-a", "count,sum", "-f", "qty", "-g", "name", args[0]]);

if (result.ExitCode != 0)
{
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}

// With no rows, or no name column, data succeeds and writes nothing, which is not JSON.
if (result.StandardOutput.Length == 0)
{
    Console.Error.WriteLine("nothing to total: no rows with a name");
    return 1;
}

using JsonDocument groups = JsonDocument.Parse(result.StandardOutput);
foreach (JsonElement group in groups.RootElement.EnumerateArray())
{
    // With no qty column a group comes back with its name and no totals.
    if (!group.TryGetProperty("qty_sum", out JsonElement sum))
    {
        Console.Error.WriteLine("nothing to total: no qty column");
        return 1;
    }

    // A name such as 7 is a JSON number, so GetString would throw.
    string name = group.GetProperty("name").ToString();
    Console.WriteLine($"{name}: count {group.GetProperty("qty_count")}, total {sum}");
}

return 0;
