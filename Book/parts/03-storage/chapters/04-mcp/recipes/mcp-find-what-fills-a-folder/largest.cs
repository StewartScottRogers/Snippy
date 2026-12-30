// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using System.Text.RegularExpressions;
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
    ["arguments"] = new[] { "--show-apparent-size", "--no-prefix", "--top", "2", folder },
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
// A name may hold a line break, so an entry ends only where the next one begins: a flag, if any, and a size.
string[] entries = Regex.Split(
    result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n").TrimEnd('\n'),
    @"\n(?=[ !.@He]? *\d+ )");

foreach (string entry in entries.Where(entry => entry.Length > 0))
{
    string[] sizeAndPath = entry.TrimStart().Split(' ', 2);
    string pathInside = Path.GetRelativePath(folder, sizeAndPath[1]).Replace('\\', '/');
    Console.WriteLine($"{sizeAndPath[0]} {pathInside}");
}

// A folder that could not be read leaves the exit code at 0, so the warnings count as failure.
string warnings = result.GetProperty("standardError").GetString()!;
Console.Error.Write(warnings);
return exitCode == 0 && warnings.Length > 0 ? 1 : exitCode;
