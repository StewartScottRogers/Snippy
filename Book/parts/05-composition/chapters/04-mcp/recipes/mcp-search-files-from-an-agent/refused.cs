// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

CallToolResult answer = await snip.CallToolAsync("snip_find", new Dictionary<string, object?>
{
    ["arguments"] = new[] { "-e", "txt", ".", "notes", "-x", "rm" },
});

JsonElement result = answer.StructuredContent!.Value;
Console.WriteLine($"isError {answer.IsError == true}");
Console.WriteLine($"exit {result.GetProperty("exitCode").GetInt32()}");
Console.Write(result.GetProperty("standardError").GetString()!.ReplaceLineEndings("\n"));
return 0;
