using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace BuyBooksOnline.Web.Services
{
    public interface ICustomerService
    {
        Task<Guid?> GetCustomerIdAsync(
            string firebaseUserId,
            string userJwt);
    }

    public sealed class CustomerService : ICustomerService
    {
        private readonly HttpClient _httpClient;
        private readonly string _supabaseUrl;
        private readonly string _supabaseApiKey;

        public CustomerService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _supabaseUrl = configuration["Supabase:Url"]
                ?? throw new InvalidOperationException(
                    "Supabase:Url is not configured.");

            _supabaseApiKey = configuration["Supabase:ApiKey"]
                ?? throw new InvalidOperationException(
                    "Supabase:ApiKey is not configured.");
        }

        public async Task<Guid?> GetCustomerIdAsync(
            string firebaseUserId,
            string userJwt)
        {
            if (string.IsNullOrWhiteSpace(firebaseUserId) ||
                string.IsNullOrWhiteSpace(userJwt))
            {
                return null;
            }

            var encodedFirebaseUserId =
                Uri.EscapeDataString(firebaseUserId);

            var requestUri =
                $"{_supabaseUrl}/rest/v1/customers" +
                $"?select=user_id&firebase_user_id=eq.{encodedFirebaseUserId}";

            using var request =
                new HttpRequestMessage(HttpMethod.Get, requestUri);

            request.Headers.Add("apikey", _supabaseApiKey);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", userJwt);

            using var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var customers =
                await response.Content.ReadFromJsonAsync<List<CustomerRecord>>();

            return customers?.FirstOrDefault()?.UserId;
        }

        private sealed class CustomerRecord
        {
            [JsonPropertyName("user_id")]
            public Guid UserId { get; set; }
        }
    }
}