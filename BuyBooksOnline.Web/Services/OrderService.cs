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
        Task<List<Order>> GetOrdersAsync(Guid customerId, string userJwt);
        Task<List<OrderStatusHistory>> GetOrderStatusHistoryAsync(Guid orderId, string userJwt);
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

        public async Task<List<Order>> GetOrdersAsync(
            Guid customerId,
            string userJwt)
        {
            var encodedCustomerId =
                Uri.EscapeDataString(customerId.ToString());

            var ordersUri =
                $"{_baseUrl}/rest/v1/orders" +
                $"?select=*&customer_id=eq.{encodedCustomerId}" +
                "&order=placed_at.desc";

            using var ordersRequest = CreateAuthenticatedRequest(
                HttpMethod.Get,
                ordersUri,
                userJwt);

            using var ordersResponse =
                await _httpClient.SendAsync(ordersRequest);

            var ordersResponseBody =
                await ordersResponse.Content.ReadAsStringAsync();

            if (!ordersResponse.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Supabase orders lookup failed with status " +
                    $"{(int)ordersResponse.StatusCode}: {ordersResponseBody}");
            }

            var orders =
                JsonSerializer.Deserialize<List<Order>>(
                    ordersResponseBody,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Order>();

            foreach (var order in orders)
            {
                var orderItemsUri =
                    $"{_baseUrl}/rest/v1/order_items" +
                    $"?select=*&order_id=eq.{order.Id}";

                using var itemsRequest = CreateAuthenticatedRequest(
                    HttpMethod.Get,
                    orderItemsUri,
                    userJwt);

                using var itemsResponse =
                    await _httpClient.SendAsync(itemsRequest);

                var itemsResponseBody =
                    await itemsResponse.Content.ReadAsStringAsync();

                if (!itemsResponse.IsSuccessStatusCode)
                {
                    throw new HttpRequestException(
                        $"Supabase order items lookup failed with status " +
                        $"{(int)itemsResponse.StatusCode}: {itemsResponseBody}");
                }

                order.Items =
                    JsonSerializer.Deserialize<List<OrderItem>>(
                        itemsResponseBody,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<OrderItem>();
            }

            return orders;
        }

        public async Task<List<OrderStatusHistory>> GetOrderStatusHistoryAsync(
            Guid orderId,
            string userJwt)
        {
            var historyUri =
                $"{_baseUrl}/rest/v1/order_status_history" +
                $"?select=*&order_id=eq.{orderId}" +
                "&order=changed_at.asc";

            using var historyRequest =
                new HttpRequestMessage(HttpMethod.Get, historyUri);

            historyRequest.Headers.Add("apikey", _apiKey);
            historyRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", userJwt);

            using var historyResponse =
                await _httpClient.SendAsync(historyRequest);

            var historyBody =
                await historyResponse.Content.ReadAsStringAsync();

            if (!historyResponse.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Supabase status history lookup failed with status " +
                    $"{(int)historyResponse.StatusCode}: {historyBody}");
            }

            var history =
                JsonSerializer.Deserialize<List<OrderStatusHistory>>(
                    historyBody,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<OrderStatusHistory>();

            var statusesUri =
                $"{_baseUrl}/rest/v1/order_statuses" +
                "?select=id,name,description";

            using var statusesRequest =
                new HttpRequestMessage(HttpMethod.Get, statusesUri);

            statusesRequest.Headers.Add("apikey", _apiKey);
            statusesRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", userJwt);

            using var statusesResponse =
                await _httpClient.SendAsync(statusesRequest);

            var statusesBody =
                await statusesResponse.Content.ReadAsStringAsync();

            if (!statusesResponse.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Supabase status lookup failed with status " +
                    $"{(int)statusesResponse.StatusCode}: {statusesBody}");
            }

            var statuses =
                JsonSerializer.Deserialize<List<StatusRecord>>(
                    statusesBody,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<StatusRecord>();

            var statusLookup = statuses.ToDictionary(
                status => status.Id,
                status => status);

            foreach (var historyEntry in history)
            {
                if (statusLookup.TryGetValue(
                    historyEntry.StatusId,
                    out var status))
                {
                    historyEntry.StatusName = status.Name;
                    historyEntry.StatusDescription = status.Description;
                }
            }

            return history;
        }

        private HttpRequestMessage CreateAuthenticatedRequest(
            HttpMethod method,
            string requestUri,
            string userJwt)
        {
            var request = new HttpRequestMessage(method, requestUri);
            request.Headers.Add("apikey", _apiKey);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", userJwt);

            return request;
        }

        private sealed class StatusRecord
        {
            public short Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
        }
    }
}
