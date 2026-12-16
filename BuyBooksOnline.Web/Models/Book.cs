using System;
using System.Text.Json.Serialization;

namespace BuyBooksOnline.Web.Models
{
    /// <summary>
    /// Represents a book in the catalog.
    /// </summary>
    public class Book
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("isbn")]
        public string? ISBN { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("publisher_id")]
        public Guid? PublisherId { get; set; }

        [JsonPropertyName("publication_date")]
        public DateTime? PublicationDate { get; set; }

        [JsonPropertyName("edition")]
        public string? Edition { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("currency_code")]
        public string CurrencyCode { get; set; } = "USD";

        [JsonPropertyName("stock_quantity")]
        public int StockQuantity { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }

        public string GetFormattedPrice()
        {
            return Price.ToString("C");
        }
    }
}
