// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using System.Text.Json;
using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["disk", "-o", "-", "--", args[0]]);
using JsonDocument export = JsonDocument.Parse(result.StandardOutput);

// The fourth item: its first item names the folder, and here the rest are files.
JsonElement folder = export.RootElement[3];
Console.WriteLine(Path.GetFileName(folder[0].GetProperty("name").GetString()));
foreach (JsonElement file in folder.EnumerateArray().Skip(1).OrderBy(file => file.GetProperty("name").GetString(), StringComparer.Ordinal))
{
    string size = file.TryGetProperty("asize", out JsonElement asize) ? asize.ToString() : "no asize";
    Console.WriteLine($"{file.GetProperty("name")}: {size}");
}

return result.ExitCode;
