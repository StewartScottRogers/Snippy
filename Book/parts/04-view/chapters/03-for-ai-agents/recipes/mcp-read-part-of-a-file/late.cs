// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Makes a file whose only zero byte is on line 301, then asks for its first and last lines.
await using McpClient snip = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "snip-mcp", Command = "snip-mcp", WorkingDirectory = Directory.GetCurrentDirectory(),
}));

File.WriteAllText("late.bin", string.Concat(Enumerable.Repeat("aaaaaaaaa\n", 300)) + "\0\n");

await AskForAsync(["--number", "--line-range", "1:1", "late.bin"]);
await AskForAsync(["--number", "--line-range", "301:", "late.bin"]);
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
