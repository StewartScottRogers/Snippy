// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
string[] words = ["error", "warn", "info", "fatal"];

// RunAsync does its work on the calling thread, so Task.Run gives each search a thread of the pool.
SnipResult[] results = await Task.WhenAll(
    words.Select(word => Task.Run(() => snip.RunAsync(["search", "-c", word, args[0]]))));

// Task.WhenAll returns the results in the order of the tasks, not the order they finished.
foreach (var (word, result) in words.Zip(results))
{
    // No match writes nothing and gives exit code 1.
    string count = result.ExitCode switch
    {
        0 => result.StandardOutput.Trim(),
        1 => "0",
        _ => "failed",
    };
    Console.WriteLine($"{word}: {count}");
    Console.Error.Write(result.StandardError);
}

return results.Any(result => result.ExitCode > 1) ? 2 : 0;
