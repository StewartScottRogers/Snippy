// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
string actual = File.ReadAllText(args[0]);
// The same against a file that does not exist.
SnipResult result = await snip.RunAsync(
    ["diff", "-u", "--label", "expected", "--label", "actual", "missing.txt", "-"],
    standardInput: actual);

Console.Write(result.StandardOutput);
Console.Error.Write(result.StandardError);
return result.ExitCode;
