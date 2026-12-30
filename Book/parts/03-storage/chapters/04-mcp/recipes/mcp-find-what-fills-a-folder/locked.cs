// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package ModelContextProtocol.Core@2.4.0

using System.Diagnostics;
using System.Runtime.CompilerServices;

// For Linux and macOS: makes a folder that cannot be opened, then runs the program named over the folder above it.
if (OperatingSystem.IsWindows())
{
    return 2;
}

Directory.CreateDirectory("home/locked");
File.SetUnixFileMode("home/locked", UnixFileMode.None);
try
{
    using Process program = Process.Start("dotnet", ["run", Beside(args[0]), "--", "home"]);
    program.WaitForExit();
    return program.ExitCode;
}
finally
{
    File.SetUnixFileMode("home/locked", UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
}

// The programs of this recipe are beside this file, not in the folder it is run in.
static string Beside(string name, [CallerFilePath] string thisFile = "") =>
    Path.Combine(Path.GetDirectoryName(thisFile)!, name);
