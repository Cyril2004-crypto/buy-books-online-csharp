namespace BuyBooksOnline.Web.Models
{
    public class OrderStatus
    {
        public short Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
    }
}
