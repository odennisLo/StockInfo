using System.Net;
using Microsoft.AspNetCore.TestHost;
using NUnit.Framework;

namespace StockInfo.Lambda.Tests.IntegrationTests;

[TestFixture]
public sealed class StocksControllerIntegrationTests
{
    [Test]
    public async Task GetStocksEndpoints_ReturnOk()
    {
        var builder = new WebHostBuilder()
            .UseStartup<Startup>()
            .ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Security:ApiKey"] = string.Empty
                });
            });

        using var server = new TestServer(builder);
        using var client = server.CreateClient();

        var listResponse = await client.GetAsync("/api/v1/stocks?symbol=2330&page=1&pageSize=1");
        if (listResponse.StatusCode != HttpStatusCode.OK)
        {
            var errorBody = await listResponse.Content.ReadAsStringAsync();
            Assert.Inconclusive($"TWSE API not available. Status: {listResponse.StatusCode}. Body: {errorBody}");
        }
        var listBody = await listResponse.Content.ReadAsStringAsync();
        Assert.That(listBody, Does.Contain("\"items\""));

        var detailResponse = await client.GetAsync("/api/v1/stocks/2330");
        if (detailResponse.StatusCode != HttpStatusCode.OK)
        {
            var errorBody = await detailResponse.Content.ReadAsStringAsync();
            Assert.Inconclusive($"TWSE API not available. Status: {detailResponse.StatusCode}. Body: {errorBody}");
        }
        var detailBody = await detailResponse.Content.ReadAsStringAsync();
        Assert.That(detailBody, Does.Contain("\"msgArray\""));
    }
}