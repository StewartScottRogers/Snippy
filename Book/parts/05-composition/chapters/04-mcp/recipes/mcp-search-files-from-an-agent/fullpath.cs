// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// The server is started in the notes folder and asked for a file by its full path.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Path.GetFullPath("notes"),
}));

CallToolResult answer = await snip.CallToolAsync("snip_view", new Dictionary<string, object?>
{
    ["arguments"] = new[] { Path.GetFullPath("private.txt") },
});

JsonElement result = answer.StructuredContent!.Value;
Console.WriteLine($"exit {result.GetProperty("exitCode").GetInt32()}");
Console.Write(result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n"));
return 0;
