// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using System.Text.Json;
using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["disk", "-n", "-p", "-o", "-", args[0]]);
if (result.ExitCode != 0)
{
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}

// The export is [format, version, info, root]; a folder is an array whose first item describes it.
using JsonDocument export = JsonDocument.Parse(result.StandardOutput);
var folders = export.RootElement[3].EnumerateArray().Skip(1)
    .Where(item => item.ValueKind == JsonValueKind.Array)
    .Select(folder => (Name: folder[0].GetProperty("name").GetString()!, Bytes: TotalBytes(folder)));

foreach (var (name, bytes) in folders.OrderByDescending(folder => folder.Bytes))
{
    Console.WriteLine($"{name} {bytes}");
}

return 0;

// A file has a length in "asize"; a folder is the sum of what is in it.
static long TotalBytes(JsonElement item) => item.ValueKind == JsonValueKind.Array
    ? item.EnumerateArray().Skip(1).Sum(TotalBytes)
    : item.TryGetProperty("asize", out JsonElement size) ? size.GetInt64() : 0;
