// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Calls the tool named first with the properties given as JSON, and prints the whole answer.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

using JsonDocument given = JsonDocument.Parse(args[1]);
Dictionary<string, object?> properties = given.RootElement
    .EnumerateObject()
    .ToDictionary(property => property.Name, property => (object?)property.Value.Clone());

try
{
    CallToolResult answer = await snip.CallToolAsync(args[0], properties);
    JsonElement result = answer.StructuredContent!.Value;
    Console.WriteLine($"exit {result.GetProperty("exitCode").GetInt32()}, isError {answer.IsError == true}");
    Console.Write(result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n"));
    Console.Write(result.GetProperty("standardError").GetString()!.ReplaceLineEndings("\n"));
}
catch (McpException refusal)
{
    Console.WriteLine(refusal.Message);
}

return 0;
