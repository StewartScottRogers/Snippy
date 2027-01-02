// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// The agent holds the new text and has not written it: diff reads it as standard input.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

CallToolResult answer = await snip.CallToolAsync("snip_diff", new Dictionary<string, object?>
{
    ["arguments"] = new[] { "-u", "--label", args[0], "--label", "proposed", args[0], "-" },
    ["standardInput"] = File.ReadAllText(args[1]),
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
Console.WriteLine($"exit {exitCode}, isError {answer.IsError == true}");
Console.Write(result.GetProperty("standardOutput").GetString());
Console.Error.Write(result.GetProperty("standardError").GetString());
return 0;
