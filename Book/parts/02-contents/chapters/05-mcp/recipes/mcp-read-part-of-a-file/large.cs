// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Makes a file too large for one call, then asks for all of it and for its end.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

File.WriteAllLines("large.txt", Enumerable.Range(1, 60_000).Select(number => $"line {number:D6}"));

await AskForAsync(["large.txt"]);
await AskForAsync(["--line-range", "59999:", "large.txt"]);
return 0;

async Task AskForAsync(string[] arguments)
{
    CallToolResult answer = await snip.CallToolAsync("snip_view", new Dictionary<string, object?>
    {
        ["arguments"] = arguments,
    });

    JsonElement result = answer.StructuredContent!.Value;
    Console.WriteLine($"exit {result.GetProperty("exitCode").GetInt32()}, isError {answer.IsError == true}");
    Console.Write(result.GetProperty("standardOutput").GetString()!.ReplaceLineEndings("\n"));
}
