// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// args[0] is a duration such as 1d, 2h or 3weeks.
SnipResult result = await snip.RunAsync(["find", "--changed-within", args[0], "-t", "f", "-0", ".", "docs"]);

foreach (string name in result.StandardOutput.Split('\0', StringSplitOptions.RemoveEmptyEntries).Order(StringComparer.Ordinal))
{
    Console.WriteLine(name);
}

Console.Error.Write(result.StandardError);
return result.ExitCode;
