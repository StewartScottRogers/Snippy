// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text;
using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

// Passes its arguments to snip_list and prints what comes back.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

CallToolResult answer = await snip.CallToolAsync("snip_list", new Dictionary<string, object?>
{
    ["arguments"] = args,
});

JsonElement result = answer.StructuredContent!.Value;
Console.Write(result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n"));
Console.Error.Write(result.GetProperty("standardError").GetString());
return result.GetProperty("exitCode").GetInt32();
