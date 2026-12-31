// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Adds up one column of a CSV file for each value of another: file, group column, value column.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

string file = args[0], groupColumn = args[1], valueColumn = args[2];

// Miller takes a comma as the gap between two names, so it cannot be told of a name that holds one.
if (groupColumn.Contains(',') || valueColumn.Contains(','))
{
    Console.Error.WriteLine("A column whose name holds a comma cannot be named here.");
    return 1;
}

// The command does not object to a column that is not there, so read the first record and look.
(int exitCode, string firstRecord) = await RunAsync("--icsv", "--ojson", "head", "-n", "1", file);
if (exitCode != 0)
{
    return exitCode;
}

if (string.IsNullOrWhiteSpace(firstRecord))
{
    Console.Error.WriteLine($"Nothing to add up: {file} has no rows.");
    return 1;
}

using JsonDocument records = JsonDocument.Parse(firstRecord);
foreach (string column in (string[])[groupColumn, valueColumn])
{
    if (!records.RootElement[0].TryGetProperty(column, out _))
    {
        Console.Error.WriteLine($"Nothing to add up: {file} has no column {column}.");
        return 1;
    }
}

(exitCode, string summary) = await RunAsync(
    "--icsv", "--ocsv",
    "stats1", "-a", "sum,count", "-f", valueColumn, "-g", groupColumn,
    "then", "sort", "-f", groupColumn,
    file);
Console.Write(summary);
return exitCode;

// Runs snip_data, and passes on what it says about a failure.
async Task<(int ExitCode, string Output)> RunAsync(params string[] arguments)
{
    CallToolResult answer = await snip.CallToolAsync("snip_data", new Dictionary<string, object?>
    {
        ["arguments"] = arguments,
    });

    JsonElement result = answer.StructuredContent!.Value;
    int code = result.GetProperty("exitCode").GetInt32();
    if (code != 0)
    {
        Console.Error.Write(result.GetProperty("standardError").GetString());
    }

    return (code, result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n"));
}
