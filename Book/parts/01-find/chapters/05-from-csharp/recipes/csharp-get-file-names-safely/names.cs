// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// -t f: files only, so that a folder named like a file is left out.
SnipResult result = await snip.RunAsync(["find", "-0", "-t", "f", "-e", args[0], "--", ".", args[1]]);
if (result.ExitCode != 0)
{
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}

// Each name ends in a NUL character, which no file name can hold.
string[] names = result.StandardOutput.Split('\0', StringSplitOptions.RemoveEmptyEntries);
Array.Sort(names, StringComparer.Ordinal);

Console.WriteLine($"{names.Length} files");
foreach (string name in names)
{
    Console.WriteLine($"[{name}]");
}

return 0;
