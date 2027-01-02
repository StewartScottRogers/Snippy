// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using System.Text.Json;
using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["disk", "-o", "-", "--", args[0]]);
if (result.ExitCode != 0)
{
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}

// Each folder level is one level of JSON, and the reader stops at 64 unless told otherwise.
JsonDocumentOptions deepTrees = new() { MaxDepth = 1_000 };
using JsonDocument export = JsonDocument.Parse(result.StandardOutput, deepTrees);

// The export is [format, version, info, root]; a folder is an array whose first item describes it.
JsonElement namedFolder = export.RootElement[3];
var folders = namedFolder.EnumerateArray()
    .Skip(1)
    .Where(IsFolder)
    .Select(folder => (Name: folder[0].GetProperty("name").GetString()!, Bytes: TotalBytes(folder)))
    .OrderByDescending(folder => folder.Bytes)
    .ThenBy(folder => folder.Name, StringComparer.Ordinal);

foreach ((string name, long bytes) in folders)
{
    Console.WriteLine($"{name} {bytes}");
}

return 0;

static bool IsFolder(JsonElement item) => item.ValueKind == JsonValueKind.Array;

// A folder holds the sum of what is in it.
static long TotalBytes(JsonElement item) => IsFolder(item)
    ? item.EnumerateArray().Skip(1).Sum(TotalBytes)
    : FileBytes(item);

// An empty file has no "asize".
static long FileBytes(JsonElement file) =>
    file.TryGetProperty("asize", out JsonElement size) ? size.GetInt64() : 0;
