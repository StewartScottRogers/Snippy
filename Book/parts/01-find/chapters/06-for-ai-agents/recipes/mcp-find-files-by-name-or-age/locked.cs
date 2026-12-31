// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Diagnostics;
using System.Runtime.CompilerServices;

// For Linux and macOS: makes a folder that cannot be opened, then runs find.cs over the folder above it.
if (OperatingSystem.IsWindows())
{
    return 2;
}

Directory.CreateDirectory("shared/locked");
File.WriteAllText("shared/locked/report-old.txt", "old\n");
File.SetUnixFileMode("shared/locked", UnixFileMode.None);
try
{
    using Process find = Process.Start("dotnet", ["run", Beside("find.cs"), "--", "report", "shared"]);
    find.WaitForExit();
    return find.ExitCode;
}
finally
{
    File.SetUnixFileMode("shared/locked", UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
}

// The programs of this recipe are beside this file, not in the folder it is run in.
static string Beside(string name, [CallerFilePath] string thisFile = "") =>
    Path.Combine(Path.GetDirectoryName(thisFile)!, name);
