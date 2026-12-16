using System;
using System.Collections.Generic;

namespace BuyBooksOnline.Web.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime PlacedAt { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public decimal ShippingFee { get; set; }
        public decimal TaxAmount { get; set; }
        public string ShippingName { get; set; } = string.Empty;
        public string ShippingAddressLine1 { get; set; } = string.Empty;
        public string? ShippingAddressLine2 { get; set; }
        public string ShippingCity { get; set; } = string.Empty; // Default value added
        public string? ShippingRegion { get; set; }
        public string? ShippingPostalCode { get; set; }
        public string ShippingCountryCode { get; set; } = string.Empty;
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
