// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
using CancellationTokenSource timeLimit = new(TimeSpan.FromSeconds(5));

// A filter that never ends: a call that waited for it would not come back before the time limit.
Task<SnipResult> endless = snip.RunAsync(["json", "-n", "def forever: forever; forever"], cancellationToken: timeLimit.Token);
Console.WriteLine($"returned while the command ran: {!endless.IsCompleted}");

try
{
    await endless;
}
catch (OperationCanceledException)
{
    Console.WriteLine("stopped");
}
