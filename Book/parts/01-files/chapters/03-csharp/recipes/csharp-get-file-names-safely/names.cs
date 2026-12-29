// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["find", "-0", "-e", args[0], ".", "docs"]);

// Each name ends in a NUL character, which no file name can hold.
string[] names = result.StandardOutput.Split('\0', StringSplitOptions.RemoveEmptyEntries);
Array.Sort(names, StringComparer.Ordinal);

Console.WriteLine($"{names.Length} files");
foreach (string name in names)
{
    Console.WriteLine($"[{name.Replace('\\', '/')}]");
}

return result.ExitCode;
