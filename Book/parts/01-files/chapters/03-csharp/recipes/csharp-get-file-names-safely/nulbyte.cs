// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.

// The system refuses to make a file whose name holds a NUL character.
try
{
    File.WriteAllText("a\0b.txt", "");
    Console.WriteLine("made");
}
catch (ArgumentException)
{
    Console.WriteLine("refused");
}
