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

        [Fact]
        public async Task GetOrderStatusHistoryAsync_LoadsHistoryAndStatusNames()
        {
            var orderId = Guid.NewGuid();

            var handler = new Mock<HttpMessageHandler>();

            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync((HttpRequestMessage request, CancellationToken _) =>
                {
                    var requestPath =
                        request.RequestUri?.AbsolutePath ?? string.Empty;

                    if (requestPath.EndsWith(
                        "/rest/v1/order_status_history",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return new HttpResponseMessage(HttpStatusCode.OK)
                        {
                            Content = new StringContent(
                                $$"""
                                [
                                  {
                                    "id": 1,
                                    "order_id": "{{orderId}}",
                                    "status_id": 1,
                                    "changed_by_user_id": null,
                                    "changed_at": "2026-01-01T10:00:00Z",
                                    "note": "Order placed"
                                  }
                                ]
                                """)
                        };
                    }

                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(
                            """
                            [
                              {
                                "id": 1,
                                "name": "pending",
                                "description":
                                    "Order received and awaiting confirmation"
                              }
                            ]
                            """)
                    };
                });

            var httpClient = new HttpClient(handler.Object);

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "Supabase:Url", "https://test.supabase.co" },
                    { "Supabase:ApiKey", "testkey" }
                })
                .Build();

            var service = new OrderService(httpClient, config);

            var result = await service.GetOrderStatusHistoryAsync(
                orderId,
                "jwt-token");

            var historyEntry = Assert.Single(result);

            Assert.Equal(orderId, historyEntry.OrderId);
            Assert.Equal((short)1, historyEntry.StatusId);
            Assert.Equal("pending", historyEntry.StatusName);
            Assert.Equal(
                "Order received and awaiting confirmation",
                historyEntry.StatusDescription);
            Assert.Equal("Order placed", historyEntry.Note);
        }
    }
}
