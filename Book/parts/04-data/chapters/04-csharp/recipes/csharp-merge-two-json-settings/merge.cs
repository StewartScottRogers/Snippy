// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using System.Text.Json;
using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// -s reads both files into one array; * merges objects all the way down.
SnipResult result = await snip.RunAsync(["json", "-s", ".[0] * .[1]", "defaults.json", args[0]]);
if (result.ExitCode != 0)
{
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}

using JsonDocument settings = JsonDocument.Parse(result.StandardOutput);
JsonElement log = settings.RootElement.GetProperty("log");
Console.WriteLine(log.GetProperty("level").GetString());
Console.WriteLine(log.GetProperty("file").GetString());
Console.WriteLine(settings.RootElement.GetProperty("name").GetString());
Console.WriteLine(settings.RootElement.GetProperty("tags").GetArrayLength());
return 0;
