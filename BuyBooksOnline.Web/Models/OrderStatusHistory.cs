using System;
using System.Text.Json.Serialization;

namespace BuyBooksOnline.Web.Models
{
    public class OrderStatusHistory
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("order_id")]
        public Guid OrderId { get; set; }

        [JsonPropertyName("status_id")]
        public short StatusId { get; set; }

        [JsonPropertyName("changed_by_user_id")]
        public Guid? ChangedByUserId { get; set; }

        [JsonPropertyName("changed_at")]
        public DateTime ChangedAt { get; set; }

        [JsonPropertyName("note")]
        public string? Note { get; set; }

        [JsonPropertyName("status_name")]
        public string StatusName { get; set; } = string.Empty;

        [JsonPropertyName("status_description")]
        public string StatusDescription { get; set; } = string.Empty;
    }
}
