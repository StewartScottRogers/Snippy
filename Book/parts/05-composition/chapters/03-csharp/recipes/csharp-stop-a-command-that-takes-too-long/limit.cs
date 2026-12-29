// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));

try
{
    SnipResult result = await snip.RunAsync(["json", "-n", args[0]], cancellationToken: timeout.Token);
    Console.Write(result.StandardOutput.ReplaceLineEndings("\n"));
    return result.ExitCode;
}
catch (OperationCanceledException)
{
    Console.WriteLine("stopped: took too long");
    return 3;
}
