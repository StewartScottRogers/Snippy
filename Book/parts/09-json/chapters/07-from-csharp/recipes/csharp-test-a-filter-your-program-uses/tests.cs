// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
#:sdk MSTest.Sdk@4.5.3
#:package Snippy.Snip.Api@0.1.0-preview.11

using Snip.Api;

[TestClass]
public sealed class OrderFilterTests
{
    private const string Filter = "[.[] | select(.total > 10)] | length";

    [TestMethod]
    [DataRow("[{\"total\":5},{\"total\":40}]", "1")]
    [DataRow("[]", "0")]
    public async Task CountsOrdersOverTen(string orders, string expected)
    {
        SnipResult result = await SnipClients.CreateDefault().RunAsync(["json", Filter], orders);

        Assert.AreEqual(0, result.ExitCode, result.StandardError);
        Assert.AreEqual(expected, result.StandardOutput.Trim());
    }
}
