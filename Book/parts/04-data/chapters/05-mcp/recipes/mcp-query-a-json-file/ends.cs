// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Says how the lines that snip_json writes end.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

CallToolResult answer = await snip.CallToolAsync("snip_json", new Dictionary<string, object?>
{
    ["arguments"] = new[] { "-r", ".service", "config.json" },
});

string output = answer.StructuredContent!.Value.GetProperty("standardOutput").GetString()!;
Console.WriteLine(output.EndsWith("\r\n") ? "carriage return and line feed" : "line feed");
return 0;
