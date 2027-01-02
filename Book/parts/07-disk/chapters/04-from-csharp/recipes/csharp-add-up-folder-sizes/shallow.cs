// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using System.Text.Json;
using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["disk", "-o", "-", "--", args[0]]);

// The same text, read with the reader's own limit on depth.
try
{
    using JsonDocument export = JsonDocument.Parse(result.StandardOutput);
    Console.WriteLine("read");
}
catch (JsonException)
{
    Console.WriteLine("too deep");
}

return result.ExitCode;
