// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Lists each tool with the properties its input schema names.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

IList<McpClientTool> tools = await snip.ListToolsAsync();

foreach (McpClientTool tool in tools.OrderBy(tool => tool.Name, StringComparer.Ordinal))
{
    IEnumerable<string> properties = tool.JsonSchema
        .GetProperty("properties")
        .EnumerateObject()
        .Select(property => $"{property.Name} ({DescribeType(property.Value)})");

    Console.WriteLine($"{tool.Name}: {string.Join(", ", properties)}");
}

return 0;

static string DescribeType(JsonElement schema)
{
    string type = schema.GetProperty("type").GetString()!;
    return type == "array" ? $"array of {DescribeType(schema.GetProperty("items"))}" : type;
}
