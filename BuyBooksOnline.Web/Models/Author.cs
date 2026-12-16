using System;

namespace BuyBooksOnline.Web.Models
{
    public class Author
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string? Biography { get; set; }
    }
}
