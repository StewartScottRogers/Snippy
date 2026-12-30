// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Passes its arguments to snip_find and prints the paths in a fixed order.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

CallToolResult answer = await snip.CallToolAsync("snip_find", new Dictionary<string, object?>
{
    ["arguments"] = args,
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
if (exitCode != 0)
{
    Console.Error.Write(result.GetProperty("standardError").GetString());
    return exitCode;
}

IEnumerable<string> paths = result
    .GetProperty("standardOutput")
    .GetString()!
    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
    .Select(path => path.TrimEnd('\r'))
    .Order(StringComparer.Ordinal);

foreach (string path in paths)
{
    Console.WriteLine(path);
}

return 0;
