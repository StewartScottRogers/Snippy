// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Encodings.Web;
using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Groups the files under the named folders that hold the same bytes.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

const string GroupHeading = "=";

CallToolResult answer = await snip.CallToolAsync("snip_duplicates", new Dictionary<string, object?>
{
    // A heading of our own before each group, and a null character after every heading and name.
    ["arguments"] = (string[])["-r", "-z", "-0", "-f", GroupHeading, .. args],
});

JsonElement result = answer.StructuredContent!.Value;
int exitCode = result.GetProperty("exitCode").GetInt32();
string warnings = result.GetProperty("standardError").GetString()!;

List<List<string>> groups = [];
foreach (string entry in result.GetProperty("standardOutput").GetString()!.Split('\0', StringSplitOptions.RemoveEmptyEntries))
{
    if (entry == GroupHeading)
    {
        groups.Add([]);
        continue;
    }

    groups[^1].Add(entry);
}

// The order in which files are met can differ, so sort within each group and then the groups.
// Each group is one line, a JSON array: a name may hold any character and still be told apart.
IEnumerable<string> report = groups
    .Select(group => $"[{string.Join(", ", group.Order(StringComparer.Ordinal).Select(Quote))}]")
    .Order(StringComparer.Ordinal);

foreach (string line in report)
{
    Console.WriteLine(line);
}

// A folder that could not be read leaves the exit code at 0, so the warnings count as failure.
Console.Error.Write(warnings);
return exitCode == 0 && warnings.Length > 0 ? 1 : exitCode;

static string Quote(string name) => $"\"{JsonEncodedText.Encode(name, JavaScriptEncoder.UnsafeRelaxedJsonEscaping)}\"";
