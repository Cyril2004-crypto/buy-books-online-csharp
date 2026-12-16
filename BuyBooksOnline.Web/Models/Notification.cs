using System;

namespace BuyBooksOnline.Web.Models
{
    /// <summary>
    /// Represents a notification sent to a user.
    /// </summary>
    public class Notification
    {
        public Guid Id { get; set; }
        public Guid RecipientUserId { get; set; }
        public long? StatusHistoryId { get; set; }
        public string Channel { get; set; } = default!; // 'email', 'push', 'sms', 'in_app'
        public string DeliveryStatus { get; set; } = "queued"; // 'queued', 'sent', 'failed', 'read'
        public string Message { get; set; } = default!;
        public string? ProviderMessageId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
    }
}
