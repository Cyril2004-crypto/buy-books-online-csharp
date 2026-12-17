using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BuyBooksOnline.Web.Models
{
    public class Order
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("customer_id")]
        public Guid CustomerId { get; set; }

        [JsonPropertyName("placed_at")]
        public DateTime PlacedAt { get; set; }

        [JsonPropertyName("currency_code")]
        public string CurrencyCode { get; set; } = string.Empty;

        [JsonPropertyName("shipping_fee")]
        public decimal ShippingFee { get; set; }

        [JsonPropertyName("tax_amount")]
        public decimal TaxAmount { get; set; }

        [JsonPropertyName("shipping_name")]
        public string ShippingName { get; set; } = string.Empty;

        [JsonPropertyName("shipping_address_line1")]
        public string ShippingAddressLine1 { get; set; } = string.Empty;

        [JsonPropertyName("shipping_address_line2")]
        public string? ShippingAddressLine2 { get; set; }

        [JsonPropertyName("shipping_city")]
        public string ShippingCity { get; set; } = string.Empty;

        [JsonPropertyName("shipping_region")]
        public string? ShippingRegion { get; set; }

        [JsonPropertyName("shipping_postal_code")]
        public string? ShippingPostalCode { get; set; }

        [JsonPropertyName("shipping_country_code")]
        public string ShippingCountryCode { get; set; } = string.Empty;

        [JsonPropertyName("items")]
        public List<OrderItem> Items { get; set; } = new();
    }
}
