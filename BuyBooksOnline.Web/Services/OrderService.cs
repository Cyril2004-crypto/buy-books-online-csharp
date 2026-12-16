using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Configuration;
using BuyBooksOnline.Web.Models;

namespace BuyBooksOnline.Web.Services
{
    /// <summary>
    /// Service for handling order operations, including calling the place_order RPC.
    /// </summary>
    public interface IOrderService
    {
        Task<Guid> PlaceOrderAsync(Order order, IEnumerable<OrderItem> items, string userJwt);
    }

    public class OrderService : IOrderService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly string _apiKey;

        public OrderService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["Supabase:Url"]!;
            _apiKey = config["Supabase:ApiKey"]!;
        }

        public async Task<Guid> PlaceOrderAsync(
            Order order,
            IEnumerable<OrderItem> items,
            string userJwt)
        {
            var payload = new
            {
                p_items = items.Select(item => new
                {
                    book_id = item.BookId,
                    quantity = item.Quantity
                }),
                p_shipping_name = order.ShippingName,
                p_shipping_address_line1 = order.ShippingAddressLine1,
                p_shipping_address_line2 = order.ShippingAddressLine2,
                p_shipping_city = order.ShippingCity,
                p_shipping_region = order.ShippingRegion,
                p_shipping_postal_code = order.ShippingPostalCode,
                p_shipping_country_code = order.ShippingCountryCode
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_baseUrl}/rest/v1/rpc/place_order")
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json")
            };

            request.Headers.Add("apikey", _apiKey);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", userJwt);

            using var response = await _httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Supabase place_order failed with status " +
                    $"{(int)response.StatusCode}: {responseBody}");
            }

            using var document = JsonDocument.Parse(responseBody);

            return document.RootElement.ValueKind == JsonValueKind.String
                ? Guid.Parse(document.RootElement.GetString()!)
                : document.RootElement.GetProperty("id").GetGuid();
        }
    }
}
