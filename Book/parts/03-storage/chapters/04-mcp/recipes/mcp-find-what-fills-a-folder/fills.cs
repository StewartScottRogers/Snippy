// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Lists what is in a folder with the bytes each part holds, largest first.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

CallToolResult answer = await snip.CallToolAsync("snip_disk", new Dictionary<string, object?>
{
    ["arguments"] = new[] { "--non-interactive", "--show-apparent-size", "--no-prefix", args[0] },
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
if (exitCode != 0)
{
    Console.Error.Write(result.GetProperty("standardError").GetString());
    return exitCode;
}

string[] lines = result
    .GetProperty("standardOutput")
    .GetString()!
    .Split('\n', StringSplitOptions.RemoveEmptyEntries);

foreach (string line in lines)
{
    // The first column is a flag, such as e for an empty folder; the size and the name follow it.
    string[] sizeAndName = line[1..].TrimEnd('\r').TrimStart().Split(' ', 2);
    Console.WriteLine($"{sizeAndName[0]} {sizeAndName[1]}");
}

return 0;
