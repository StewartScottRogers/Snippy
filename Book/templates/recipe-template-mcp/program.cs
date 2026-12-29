// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@VERSION

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// snip-mcp talks over standard input and output, and works in the folder it is started in.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

CallToolResult answer = await snip.CallToolAsync("snip_search", new Dictionary<string, object?>
{
    ["arguments"] = new[] { "-n", "--sort", "path", args[0], "notes" },
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
Console.WriteLine($"exit {exitCode}, isError {answer.IsError == true}");
Console.Write(result.GetProperty("standardOutput").GetString());
return exitCode;
