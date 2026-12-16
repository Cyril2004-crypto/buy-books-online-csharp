using BuyBooksOnline.Web.Models;

public class SessionStateService
{
    public string? IdToken { get; set; }
    public string? LocalId { get; set; }
    public string? Email { get; set; }

    public List<OrderItem> Cart { get; set; } = new();
    public void ClearCart() => Cart.Clear();
}
