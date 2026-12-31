// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Runtime.CompilerServices;
using System.Text.Json;
using ModelContextProtocol.Client;

// Starts the server as the mcp.json beside this file says, and counts its tools.
string here = Path.GetDirectoryName(ThisFile())!;
using JsonDocument settings = JsonDocument.Parse(File.ReadAllText(Path.Combine(here, "mcp.json")));
JsonElement server = settings.RootElement.GetProperty("mcpServers").GetProperty("snip");

await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp",
    Command = server.GetProperty("command").GetString()!,
    Arguments = [.. server.GetProperty("args").EnumerateArray().Select(argument => argument.GetString()!)],
}));

IList<McpClientTool> tools = await snip.ListToolsAsync();
Console.WriteLine($"{tools.Count} tools, snip_search {(tools.Any(tool => tool.Name == "snip_search") ? "among them" : "missing")}");

static string ThisFile([CallerFilePath] string path = "") => path;
