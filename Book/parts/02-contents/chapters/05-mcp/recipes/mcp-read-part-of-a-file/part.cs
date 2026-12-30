// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using System.Text.RegularExpressions;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Asks for some lines of a file: the file first, then the range, such as 2:4.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

CallToolResult answer = await snip.CallToolAsync("snip_view", new Dictionary<string, object?>
{
    ["arguments"] = new[] { "--number", "--line-range", args[1], args[0] },
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
if (exitCode != 0)
{
    Console.Error.Write(result.GetProperty("standardError").GetString());
    return exitCode;
}

string lines = result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n");

// A binary file gets a warning where its numbered lines would be, and exit code 0.
if (lines.Contains("[bat warning]") && !Regex.IsMatch(lines, @"^ *\d+ "))
{
    Console.Error.Write(lines);
    return 1;
}

Console.Write(lines);
return 0;
