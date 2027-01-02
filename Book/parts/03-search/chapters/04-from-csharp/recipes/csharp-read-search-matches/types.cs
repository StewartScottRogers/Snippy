// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using System.Text.Json;
using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["search", "--json", "--sort", "path", "--", args[0], args[1]]);

// The type of each message, in the order written.
foreach (string line in result.StandardOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    using JsonDocument message = JsonDocument.Parse(line);
    Console.WriteLine(message.RootElement.GetProperty("type").GetString());
}

return result.ExitCode;
