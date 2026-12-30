// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Lists the two largest files anywhere under a folder, by their paths inside it.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

string folder = Path.GetFullPath(args[0]);

CallToolResult answer = await snip.CallToolAsync("snip_disk", new Dictionary<string, object?>
{
    ["arguments"] = new[] { "--non-interactive", "--show-apparent-size", "--no-prefix", "--top", "2", folder },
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
    string[] sizeAndPath = line.TrimEnd('\r').TrimStart().Split(' ', 2);
    string pathInside = Path.GetRelativePath(folder, sizeAndPath[1]).Replace('\\', '/');
    Console.WriteLine($"{sizeAndPath[0]} {pathInside}");
}

return 0;
