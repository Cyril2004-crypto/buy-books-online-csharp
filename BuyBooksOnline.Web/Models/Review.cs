using System;

namespace BuyBooksOnline.Web.Models
{
    /// <summary>
    /// Represents a review for a book.
    /// </summary>
    public class Review
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid BookId { get; set; }
        public short Rating { get; set; }
        public string? ReviewText { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
