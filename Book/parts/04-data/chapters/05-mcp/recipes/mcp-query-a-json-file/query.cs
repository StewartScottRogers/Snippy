// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Runs a jq filter over a JSON file: the filter first, then the file.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

CallToolResult answer = await snip.CallToolAsync("snip_json", new Dictionary<string, object?>
{
    ["arguments"] = new[] { "-r", args[0], args[1] },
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
