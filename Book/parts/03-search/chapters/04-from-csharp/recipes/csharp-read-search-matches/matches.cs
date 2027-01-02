// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using System.Text;
using System.Text.Json;
using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["search", "--json", "--sort", "path", "--", args[0], args[1]]);
Console.Error.Write(result.StandardError);

// One JSON message to a line; only those of type "match" are results.
foreach (string line in result.StandardOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    using JsonDocument message = JsonDocument.Parse(line);
    if (message.RootElement.GetProperty("type").GetString() != "match")
    {
        continue;
    }

    JsonElement data = message.RootElement.GetProperty("data");
    string path = TextOf(data.GetProperty("path")).Replace(Path.DirectorySeparatorChar, '/');
    int number = data.GetProperty("line_number").GetInt32();
    string text = TextOf(data.GetProperty("lines")).TrimEnd();
    Console.WriteLine($"{path}, line {number}: {text}");
}

return result.ExitCode;

// A value that is not valid UTF-8 comes as base64 under "bytes", with no "text".
static string TextOf(JsonElement value) => value.TryGetProperty("text", out JsonElement text)
    ? text.GetString()!
    : Encoding.UTF8.GetString(value.GetProperty("bytes").GetBytesFromBase64());
