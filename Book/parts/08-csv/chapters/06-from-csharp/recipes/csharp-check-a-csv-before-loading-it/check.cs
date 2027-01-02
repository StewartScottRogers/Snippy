// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// --length-mismatch finds rows with too few or too many fields. They are listed as CSV on standard error.
SnipResult result = await snip.RunAsync(["csv", "csvclean", "--length-mismatch", args[0]]);

if (result.ExitCode == 0)
{
    Console.WriteLine("ok");
    return 0;
}

// A file that cannot be read gives the same exit code, with a message in place of the list.
if (!result.StandardError.StartsWith("line_number,", StringComparison.Ordinal))
{
    Console.Error.Write(result.StandardError);
    return result.ExitCode;
}

// Let data read the list, so that quoted commas and line ends do no harm.
SnipResult faults = await snip.RunAsync(
    ["data", "--icsv", "--otsv", "--implicit-csv-header", "--headerless-tsv-output", "--allow-ragged-csv-input", "filter", "NR > 1", "then", "cut", "-f", "1,2"],
    result.StandardError);
if (faults.ExitCode != 0)
{
    Console.Error.Write(faults.StandardError);
    return faults.ExitCode;
}

foreach (string fault in faults.StandardOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    string[] fields = fault.TrimEnd('\r').Split('\t');
    // line_number leaves out the heading's line, so add it back.
    Console.WriteLine($"line {int.Parse(fields[0]) + 1}: {fields[1]}");
}

return result.ExitCode;
