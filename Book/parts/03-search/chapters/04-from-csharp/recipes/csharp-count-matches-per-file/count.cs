// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using System.Text.RegularExpressions;
using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// --null puts a NUL character between a file's name and its count. "--" ends the options.
SnipResult result = await snip.RunAsync(
    ["search", "-c", "--null", "--path-separator", "/", "--", args[0], args[1]]);

// A record is a name, a NUL, digits and a line end. A name may itself hold a colon or a line end.
var counts = Regex.Matches(result.StandardOutput, @"([^\0]+)\0(\d+)\r?\n")
    .Select(record => (File: record.Groups[1].Value, Lines: int.Parse(record.Groups[2].Value)))
    .OrderByDescending(count => count.Lines)
    .ThenBy(count => count.File, StringComparer.Ordinal);

foreach (var (file, lines) in counts)
{
    Console.WriteLine($"{lines} {file}");
}

Console.Error.Write(result.StandardError);
return result.ExitCode;
