// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using System.Text.Json;
using Snip.Api;

SnipResult result = await SnipClients.CreateDefault()
    .RunAsync(["data", "--icsv", "--ojson", "sort", "-nr", "qty", args[0]]);

if (result.ExitCode != 0)
{
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}

// With no rows, data writes nothing at all, which is not JSON.
if (result.StandardOutput.Length == 0)
{
    return 0;
}

using JsonDocument records = JsonDocument.Parse(result.StandardOutput);
foreach (JsonElement record in records.RootElement.EnumerateArray())
{
    string name = record.GetProperty("name").GetString()!;
    int quantity = record.GetProperty("qty").GetInt32();
    Console.WriteLine($"{name}: {quantity}");
}

return 0;
