// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult found = await snip.RunAsync(["find", "-0", "-e", "txt", "--", ".", args[1]]);
if (found.ExitCode != 0)
{
    Console.Error.Write(found.StandardError);
    return found.ExitCode;
}

// Sorted, so that names ranked equal come out in the same order every time.
IEnumerable<string> names = found.StandardOutput
    .Split('\0', StringSplitOptions.RemoveEmptyEntries)
    .Order(StringComparer.Ordinal);
// A NUL character ends each name, going in and coming out, so that no name is split.
string list = string.Concat(names.Select(name => name + "\0"));

// The output of one command is the standard input of the next.
SnipResult ranked = await snip.RunAsync(["fuzzy", "--read0", "--print0", "--no-extended", "-f", args[0]], list);

foreach (string name in ranked.StandardOutput.Split('\0', StringSplitOptions.RemoveEmptyEntries))
{
    Console.WriteLine(name);
}

return ranked.ExitCode;
