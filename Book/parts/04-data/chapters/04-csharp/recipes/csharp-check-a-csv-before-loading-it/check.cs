// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:package Snippy.Snip.Api@0.1.0-preview.6

using Snip.Api;

SnipClient snip = SnipClients.CreateDefault();
// -a turns on every check. Faults are listed as CSV on standard error.
SnipResult result = await snip.RunAsync(["csv", "csvclean", "-a", args[0]]);

if (result.ExitCode == 0)
{
    Console.WriteLine("ok");
    return 0;
}

// Let data read the fault list, so that quoted commas do no harm.
SnipResult faults = await snip.RunAsync(
    ["data", "--icsv", "--otsv", "--implicit-csv-header", "--headerless-tsv-output", "--allow-ragged-csv-input", "filter", "NR > 1", "then", "cut", "-f", "1,2"],
    result.StandardError);

foreach (string row in faults.StandardOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    string[] fields = row.TrimEnd('\r').Split('\t');
    Console.WriteLine($"line {fields[0]}: {fields[1]}");
}

return result.ExitCode;
