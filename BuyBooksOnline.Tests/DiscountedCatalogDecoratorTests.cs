using Moq; // Add this namespace

using BuyBooksOnline.Web.Models;
using BuyBooksOnline.Web.Patterns.Structural;
using BuyBooksOnline.Web.Services;

namespace BuyBooksOnline.Tests
{
    public class DiscountedCatalogDecoratorTests
    {
        [Fact]
        public async Task GetBooksAsync_AppliesDiscountWithoutMutatingUnderlyingData()
        {
            // Arrange
            var books = new List<Book>
            {
                new Book { Id = Guid.NewGuid(), Title = "Book1", Price = 100m },
                new Book { Id = Guid.NewGuid(), Title = "Book2", Price = 50m }
            };
            var mockCatalog = new Mock<ICatalogService>();
            mockCatalog.Setup(s => s.GetBooksAsync()).ReturnsAsync(books);

            var decorator = new DiscountedCatalogDecorator(mockCatalog.Object, 10); // 10% discount

            // Act
            var discounted = await decorator.GetBooksAsync();

            // Assert
            var discountedList = new List<Book>(discounted);
            Assert.Equal(90m, discountedList[0].Price);
            Assert.Equal(45m, discountedList[1].Price);

            // Underlying data not mutated
            Assert.Equal(100m, books[0].Price);
            Assert.Equal(50m, books[1].Price);
        }
    }
}
