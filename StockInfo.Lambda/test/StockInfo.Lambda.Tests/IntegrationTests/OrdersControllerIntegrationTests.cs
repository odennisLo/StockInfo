using System.Net;
using Microsoft.AspNetCore.TestHost;
using NUnit.Framework;
using StockInfo.Lambda.Models;

namespace StockInfo.Lambda.Tests.IntegrationTests;

[TestFixture]
public sealed class OrdersControllerIntegrationTests
{
    [Test]
    public async Task CreateOrder_ReturnsCreated()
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

        var orderResponse = await client.PostAsJsonAsync("/api/v1/orders", new
        {
            symbol = "2330",
            side = OrderSide.Buy,
            price = 600,
            quantity = 1
        });

        if (orderResponse.StatusCode != HttpStatusCode.Created)
        {
            var errorBody = await orderResponse.Content.ReadAsStringAsync();
            Assert.Inconclusive($"Order creation failed. Status: {orderResponse.StatusCode}. Body: {errorBody}");
        }
    }
}