// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Diagnostics;
using System.Runtime.CompilerServices;

// Makes an empty folder, which a fixture cannot, then runs fills.cs over the folder above it.
Directory.CreateDirectory("spare/nothing");
using Process fills = Process.Start("dotnet", ["run", Beside("fills.cs"), "--", "spare"]);
fills.WaitForExit();
return fills.ExitCode;

// The programs of this recipe are beside this file, not in the folder it is run in.
static string Beside(string name, [CallerFilePath] string thisFile = "") =>
    Path.Combine(Path.GetDirectoryName(thisFile)!, name);
