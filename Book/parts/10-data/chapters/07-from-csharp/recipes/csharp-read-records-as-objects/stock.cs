// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using System.Globalization;
using System.Text.Json;
using Snip.Api;

// --infer-none keeps every value as text, so this program decides what is a number.
SnipResult result = await SnipClients.CreateDefault()
    .RunAsync(["data", "--icsv", "--ojson", "--infer-none", "cat", args[0]]);

if (result.ExitCode != 0)
{
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}

// With no rows, data writes nothing at all, which is not JSON.
if (result.StandardOutput.Length == 0)
{
    Console.WriteLine("no records");
    return 0;
}

using JsonDocument records = JsonDocument.Parse(result.StandardOutput);
IEnumerable<StockItem> items = records.RootElement
    .EnumerateArray()
    .Select(record => new StockItem(
        record.GetProperty("name").GetString()!,
        int.Parse(record.GetProperty("qty").GetString()!, CultureInfo.InvariantCulture)))
    .OrderByDescending(item => item.Quantity);

foreach (StockItem item in items)
{
    Console.WriteLine($"{item.Name}: {item.Quantity}");
}

return 0;

record StockItem(string Name, int Quantity);
