// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// The agent already holds the text, so it sends it with the call and writes no file.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

string stockList = "item,units\nink,5\npen,9\npad,2\n";

CallToolResult answer = await snip.CallToolAsync("snip_data", new Dictionary<string, object?>
{
    ["arguments"] = new[] { "--icsv", "--ocsv", "sort", "-nr", "units" },
    ["standardInput"] = stockList,
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
if (exitCode != 0)
{
    Console.Error.Write(result.GetProperty("standardError").GetString());
    return exitCode;
}

Console.Write(result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n"));
return 0;
