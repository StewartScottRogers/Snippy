// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using System.Text.Json;
using Snip.Api;

// What the program would meet without its two precautions, and with JsonSerializer.
SnipResult result = await SnipClients.CreateDefault().RunAsync(["data", "--icsv", "--ojson", "cat", args[0]]);
using JsonDocument records = JsonDocument.Parse(result.StandardOutput);
JsonElement name = records.RootElement[0].GetProperty("name");
Console.WriteLine($"name: {name.ValueKind}");
Report("GetString", () => name.GetString());
Report("parsing nothing", () => JsonDocument.Parse(""));
Report("JsonSerializer", () => JsonSerializer.Deserialize<StockItem[]>("[]"));

static void Report(string what, Func<object?> call)
{
    try
    {
        call();
        Console.WriteLine($"{what}: works");
    }
    catch (Exception failure) when (failure is InvalidOperationException or JsonException)
    {
        Console.WriteLine($"{what}: throws");
    }
}

record StockItem(string Name, int Quantity);
