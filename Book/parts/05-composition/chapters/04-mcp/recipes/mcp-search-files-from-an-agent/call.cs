// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Calls the tool named first with the arguments after it, on a server started
// in the notes folder with a made-up secret in its environment.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Path.GetFullPath("notes"),
    EnvironmentVariables = new Dictionary<string, string?> { ["DEMO_SECRET"] = "not-for-agents" },
}));

CallToolResult answer = await snip.CallToolAsync(args[0], new Dictionary<string, object?>
{
    ["arguments"] = args[1..],
});

JsonElement result = answer.StructuredContent!.Value;
Console.WriteLine($"exit {result.GetProperty("exitCode").GetInt32()}");
Console.Write(result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n"));
Console.Write(result.GetProperty("standardError").GetString()!.ReplaceLineEndings("\n"));
return 0;
