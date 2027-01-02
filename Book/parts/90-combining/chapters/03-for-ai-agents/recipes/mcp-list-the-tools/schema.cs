// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Counts what the eleven tools' schemas and descriptions have in common.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

IList<McpClientTool> tools = await snip.ListToolsAsync();

int requiringAProperty = tools.Count(tool => tool.JsonSchema.TryGetProperty("required", out _));
int refusingOtherProperties = tools.Count(tool =>
    tool.JsonSchema.GetProperty("additionalProperties").ValueKind == JsonValueKind.False);
int sayingTheyOnlyRead = tools.Count(tool => tool.Description.Contains("This tool only reads"));

Console.WriteLine($"{tools.Count} tools");
Console.WriteLine($"{requiringAProperty} require a property");
Console.WriteLine($"{refusingOtherProperties} refuse other properties");
Console.WriteLine($"{sayingTheyOnlyRead} say they only read");
return 0;
