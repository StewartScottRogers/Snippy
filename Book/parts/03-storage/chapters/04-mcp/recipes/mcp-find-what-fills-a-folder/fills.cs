// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using System.Text.RegularExpressions;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Lists what is in a folder with the bytes each part holds, largest first.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

CallToolResult answer = await snip.CallToolAsync("snip_disk", new Dictionary<string, object?>
{
    ["arguments"] = new[] { "--show-apparent-size", "--no-prefix", args[0] },
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
// A name may hold a line break, so an entry ends only where the next one begins: a flag, if any, and a size.
string[] entries = Regex.Split(
    result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n").TrimEnd('\n'),
    @"\n(?=[ !.@He]? *\d+ )");

foreach (string entry in entries.Where(entry => entry.Length > 0))
{
    // The first column is a flag, such as e for an empty folder; the size and the name follow it.
    string[] sizeAndName = entry[1..].TrimStart().Split(' ', 2);
    Console.WriteLine($"{sizeAndName[0]} {sizeAndName[1]}");
}

// A folder that could not be read leaves the exit code at 0, so the warnings count as failure.
string warnings = result.GetProperty("standardError").GetString()!;
Console.Error.Write(warnings);
return exitCode == 0 && warnings.Length > 0 ? 1 : exitCode;
