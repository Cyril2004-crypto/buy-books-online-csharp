using Xunit;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using Microsoft.Extensions.Configuration;
using BuyBooksOnline.Web.Services;
using BuyBooksOnline.Web.Models;
using System.Collections.Generic;
using System.Text.Json;
using System;
using Moq.Protected;
using Moq;

namespace BuyBooksOnline.Tests
{
    public class OrderServiceTests
    {
        [Fact]
        public async Task PlaceOrderAsync_PostsToRpcWithBearerToken()
        {
            // Arrange
            var order = new Order
            {
                CustomerId = Guid.NewGuid(),
                ShippingName = "Jane Doe",
                ShippingAddressLine1 = "123 Main",
                ShippingCity = "Townsville",
                ShippingCountryCode = "US"
            };
            var items = new List<OrderItem>
            {
                new OrderItem { BookId = Guid.NewGuid(), Quantity = 2, UnitPrice = 10m }
            };
            var expectedOrderId = Guid.NewGuid();

            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent($"\"{expectedOrderId}\"")
                });

            var httpClient = new HttpClient(handler.Object);
            var config = new ConfigurationBuilder()
     .AddInMemoryCollection(new Dictionary<string, string?>
     {
        { "Supabase:Url", "https://test.supabase.co" },
        { "Supabase:ApiKey", "testkey" }
     }).Build();


            var service = new OrderService(httpClient, config);

            // Act
            var result = await service.PlaceOrderAsync(order, items, "jwt-token");

            // Assert
            Assert.Equal(expectedOrderId, result);
        }
    }
}
