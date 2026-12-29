// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using System.Text.Json;
using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(
    ["data", "--icsv", "--ojson", "stats1", "-a", "count,sum", "-f", "qty", "-g", "name", args[0]]);

if (result.ExitCode != 0 || result.StandardOutput.Length == 0)
{
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}

using JsonDocument groups = JsonDocument.Parse(result.StandardOutput);
foreach (JsonElement group in groups.RootElement.EnumerateArray())
{
    string name = group.GetProperty("name").ToString();
    Console.WriteLine($"{name}: {group.GetProperty("qty_count")} rows, {group.GetProperty("qty_sum")}");
}

return 0;
