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
    // Name what could not be read, and end each path with a null character, which no file name holds.
    ["arguments"] = (string[])["--show-errors", "--print0", .. args],
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
IEnumerable<string> paths = result
    .GetProperty("standardOutput")
    .GetString()!
    .Split('\0', StringSplitOptions.RemoveEmptyEntries)
    .Order(StringComparer.Ordinal);

foreach (string path in paths)
{
    Console.WriteLine(path);
}

// A folder that could not be searched can leave the exit code at 0, so the warnings count as failure.
string warnings = result.GetProperty("standardError").GetString()!;
Console.Error.Write(warnings);
return exitCode == 0 && warnings.Length > 0 ? 1 : exitCode;
