// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
string actual = File.ReadAllText(args[0]);
// The same, ignoring a carriage return at the end of a line.
SnipResult result = await snip.RunAsync(
    ["diff", "--strip-trailing-cr", "-u", "--label", "expected", "--label", "actual", "expected.txt", "-"],
    standardInput: actual);

Console.Write(result.StandardOutput);
Console.Error.Write(result.StandardError);
return result.ExitCode;
