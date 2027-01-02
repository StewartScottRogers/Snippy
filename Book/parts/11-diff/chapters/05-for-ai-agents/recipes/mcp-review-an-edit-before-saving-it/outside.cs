// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// The server starts in v1 and is asked about a file in the folder above it.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Path.Combine(Directory.GetCurrentDirectory(), "v1"),
}));

CallToolResult answer = await snip.CallToolAsync("snip_diff", new Dictionary<string, object?>
{
    ["arguments"] = args,
});

JsonElement result = answer.StructuredContent!.Value;
Console.WriteLine($"exit {result.GetProperty("exitCode").GetInt32()}, isError {answer.IsError == true}");
Console.Write(result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n"));
Console.Write(result.GetProperty("standardError").GetString()!.ReplaceLineEndings("\n"));
return 0;
