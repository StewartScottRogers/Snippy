// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Asks each tool for its help, with what that tool wants.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

(string Tool, string[] Arguments)[] requests =
[
    ("snip_csv", ["csvsql", "--help"]), ("snip_data", ["--help"]), ("snip_diff", ["--help"]),
    ("snip_disk", ["--help"]),
    ("snip_duplicates", ["-h"]), ("snip_find", ["--help"]), ("snip_fuzzy", ["--help"]),
    ("snip_json", ["--help"]), ("snip_list", ["--help"]), ("snip_search", ["--help"]), ("snip_view", ["--help"]),
];

foreach ((string tool, string[] arguments) in requests)
{
    CallToolResult answer = await snip.CallToolAsync(tool, new Dictionary<string, object?> { ["arguments"] = arguments });
    JsonElement result = answer.StructuredContent!.Value;
    bool helped = result.GetProperty("standardOutput").GetString()!.Contains("usage", StringComparison.OrdinalIgnoreCase);
    Console.WriteLine($"{tool} {string.Join(' ', arguments)}: exit {result.GetProperty("exitCode").GetInt32()}, usage {helped}");
}

return 0;
