using BuyBooksOnline.Web.Models;
using BuyBooksOnline.Web.Services; // Add this using directive
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace BuyBooksOnline.Web.Patterns.Structural
{
    public class DiscountedCatalogDecorator : ICatalogService
    {
        private readonly ICatalogService _inner;
        private readonly decimal _discountPercent;

        public DiscountedCatalogDecorator(ICatalogService inner, decimal discountPercent)
        {
            _inner = inner;
            _discountPercent = discountPercent;
        }

        public async Task<IEnumerable<Book>> GetBooksAsync()
        {
            var books = await _inner.GetBooksAsync();
            var discountMultiplier = 1 - (_discountPercent / 100m);

            return books.Select(book => new Book
            {
                Id = book.Id,
                ISBN = book.ISBN,
                Title = book.Title,
                Description = book.Description,
                PublisherId = book.PublisherId,
                PublicationDate = book.PublicationDate,
                Edition = book.Edition,
                Price = decimal.Round(book.Price * discountMultiplier, 2),
                CurrencyCode = book.CurrencyCode,
                StockQuantity = book.StockQuantity,
                IsActive = book.IsActive,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            }).ToList();
        }
    }
}
