// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

// Writes a line that is not UTF-8: "TODO caf" and the single byte E9.
Directory.CreateDirectory("latin");
File.WriteAllBytes("latin/menu.txt", [.. "TODO caf"u8, 0xE9, (byte)'\n']);

SnipClient snip = SnipClients.CreateDefault();
SnipResult result = await snip.RunAsync(["search", "--json", "TODO", "latin"]);
Console.WriteLine(result.StandardOutput.Contains("\"lines\":{\"bytes\":\"VE9ETyBjYWbpCg==\"}") ? "bytes" : "no bytes");
return result.ExitCode;
