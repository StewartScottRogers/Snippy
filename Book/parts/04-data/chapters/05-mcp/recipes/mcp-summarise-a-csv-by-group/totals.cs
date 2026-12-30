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

CallToolResult answer = await snip.CallToolAsync("snip_data", new Dictionary<string, object?>
{
    ["arguments"] = new[]
    {
        "--icsv", "--ocsv",
        "stats1", "-a", "sum,count", "-f", valueColumn, "-g", groupColumn,
        "then", "sort", "-f", groupColumn,
        file,
    },
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
if (exitCode != 0)
{
    Console.Error.Write(result.GetProperty("standardError").GetString());
    return exitCode;
}

// A column that is not there is no error to the command, so look for the columns asked for.
string summary = result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n");
if (!summary.StartsWith($"{groupColumn},{valueColumn}_sum,"))
{
    Console.Error.WriteLine($"Nothing to add up: check that {file} has columns {groupColumn} and {valueColumn}.");
    return 1;
}

Console.Write(summary);
return 0;
