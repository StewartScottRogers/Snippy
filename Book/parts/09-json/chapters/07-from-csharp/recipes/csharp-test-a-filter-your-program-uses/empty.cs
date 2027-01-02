// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipResult result = await SnipClients.CreateDefault().RunAsync(["json", "add"], "[]");

Console.WriteLine(result.StandardOutput.Trim());
return result.ExitCode;
