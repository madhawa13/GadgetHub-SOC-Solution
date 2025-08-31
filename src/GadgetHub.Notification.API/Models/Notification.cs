using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Notification.API.Models
{
    public class Notification
    {
        public int Id { get; set; }
        
        [Required]
        public int CustomerId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;
        
        [Required]
        public NotificationType Type { get; set; }
        
        [Required]
        public NotificationChannel Channel { get; set; }
        
        public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? SentAt { get; set; }
        
        public int? RelatedOrderId { get; set; }
        
        public int? RelatedQuotationId { get; set; }
        
        public string? ErrorMessage { get; set; }
        
        public int RetryCount { get; set; } = 0;
    }

    public enum NotificationType
    {
        OrderConfirmation,
        OrderStatusUpdate,
        QuotationReceived,
        DeliveryUpdate,
        OrderCancellation,
        PaymentConfirmation,
        General
    }

    public enum NotificationChannel
    {
        Email,
        SMS,
        Push,
        InApp
    }

    public enum NotificationStatus
    {
        Pending,
        Sent,
        Failed,
        Cancelled
    }
}
