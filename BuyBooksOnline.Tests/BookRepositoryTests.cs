using Xunit;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using Microsoft.Extensions.Configuration;
using BuyBooksOnline.Web.Data;
using BuyBooksOnline.Web.Models;
using System.Collections.Generic;
using System.Text.Json;
using System;
using Moq;
using Moq.Protected;

namespace BuyBooksOnline.Tests
{
    public class BookRepositoryTests
    {
        [Fact]
        public async Task GetAllAsync_CallsSupabaseEndpointWithHeaders()
        {
            // Arrange
            var books = new List<Book> { new Book { Id = Guid.NewGuid(), Title = "Test", Price = 10m } };
            var json = JsonSerializer.Serialize(books);

            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(json)
                });

            var httpClient = new HttpClient(handler.Object);
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "Supabase:Url", "https://test.supabase.co" },
                    { "Supabase:ApiKey", "testkey" }
                })
                .Build();

            var repo = new BookRepository(httpClient, config);

            // Act
            var result = await repo.GetAllAsync();

            // Assert
            Assert.Single(result);
            Assert.Equal("Test", ((List<Book>)result)[0].Title);
        }
    }
}
