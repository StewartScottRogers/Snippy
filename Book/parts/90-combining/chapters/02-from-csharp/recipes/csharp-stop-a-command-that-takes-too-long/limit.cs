// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
using CancellationTokenSource timeLimit = new(TimeSpan.FromSeconds(5));

try
{
    SnipResult result = await snip.RunAsync(["json", "-n", "--", args[0]], cancellationToken: timeLimit.Token);
    Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}
catch (OperationCanceledException)
{
    Console.WriteLine("stopped: took too long");
    // The code the timeout command uses; json has its own meanings for the small numbers.
    return 124;
}
