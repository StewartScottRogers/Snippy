// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
File.Copy("docs/old.txt", "docs/copy of old.txt", overwrite: true);

SnipResult result = await snip.RunAsync(["find", "--changed-within", "1d", "-t", "f", "copy", "docs"]);

Console.Write(result.StandardOutput);
return result.ExitCode;
