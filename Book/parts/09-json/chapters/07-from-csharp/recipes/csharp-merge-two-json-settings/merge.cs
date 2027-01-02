// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// -s reads both files into one array; * merges objects all the way down.
// -S sorts the keys and -c writes one line.
SnipResult result = await snip.RunAsync(["json", "-S", "-c", "-s", ".[0] * .[1]", "defaults.json", args[0]]);
if (result.ExitCode != 0)
{
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}

Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
return 0;
