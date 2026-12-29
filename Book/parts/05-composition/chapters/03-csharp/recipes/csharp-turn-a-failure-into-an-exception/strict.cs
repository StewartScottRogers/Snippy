// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
try
{
    string output = await SearchAsync(snip, args[0], args[1]);
    Console.WriteLine($"found {output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length}");
    return 0;
}
catch (InvalidOperationException failure)
{
    Console.Error.WriteLine(failure.Message);
    return 70;
}

// search returns 0 for a match, 1 for none and 2 when something went wrong.
static async Task<string> SearchAsync(SnipClient snip, string pattern, string path)
{
    SnipResult result = await snip.RunAsync(["search", "--sort", "path", "--", pattern, path]);
    return result.ExitCode is 0 or 1
        ? result.StandardOutput
        : throw new InvalidOperationException($"search failed ({result.ExitCode}): {result.StandardError}");
}
