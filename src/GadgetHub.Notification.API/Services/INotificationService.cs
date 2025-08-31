using GadgetHub.Notification.API.Models;

namespace GadgetHub.Notification.API.Services
{
    public interface INotificationService
    {
        Task<Models.Notification> SendNotificationAsync(int customerId, string subject, string message, NotificationType type, NotificationChannel channel, int? relatedOrderId = null, int? relatedQuotationId = null);
        Task<Models.Notification> GetNotificationAsync(int notificationId);
        Task<List<Models.Notification>> GetCustomerNotificationsAsync(int customerId);
        Task<bool> RetryFailedNotificationAsync(int notificationId);
        Task<List<Models.Notification>> GetFailedNotificationsAsync();
        Task SendOrderConfirmationAsync(int customerId, int orderId);
        Task SendOrderStatusUpdateAsync(int customerId, int orderId, string status);
        Task SendQuotationReceivedAsync(int customerId, int quotationId);
        Task SendDeliveryUpdateAsync(int customerId, int orderId, string trackingInfo);
    }
}
