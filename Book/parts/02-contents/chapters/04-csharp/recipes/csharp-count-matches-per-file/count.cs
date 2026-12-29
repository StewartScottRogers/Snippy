// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// --null puts a NUL character between a file's name and its count.
SnipResult result = await snip.RunAsync(["search", "-c", "--null", args[0], "src"]);

var counts = result.StandardOutput
    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
    .Select(line => line.Split('\0'))
    .Select(parts => (File: parts[0].Replace('\\', '/'), Lines: int.Parse(parts[1])));

foreach (var (file, lines) in counts.OrderByDescending(count => count.Lines).ThenBy(count => count.File, StringComparer.Ordinal))
{
    Console.WriteLine($"{lines} {file}");
}

Console.Error.Write(result.StandardError);
return result.ExitCode;
