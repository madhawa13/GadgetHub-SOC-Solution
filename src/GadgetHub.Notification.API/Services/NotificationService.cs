using Microsoft.EntityFrameworkCore;
using GadgetHub.Notification.API.Data;
using GadgetHub.Notification.API.Models;

namespace GadgetHub.Notification.API.Services
{
    public class NotificationService : INotificationService
    {
        private readonly NotificationDbContext _context;
        private readonly ILogger<NotificationService> _logger;
        private readonly IConfiguration _configuration;

        public NotificationService(
            NotificationDbContext context,
            ILogger<NotificationService> logger,
            IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<Models.Notification> SendNotificationAsync(
            int customerId, 
            string subject, 
            string message, 
            NotificationType type, 
            NotificationChannel channel, 
            int? relatedOrderId = null, 
            int? relatedQuotationId = null)
        {
            try
            {
                var notification = new Models.Notification
                {
                    CustomerId = customerId,
                    Subject = subject,
                    Message = message,
                    Type = type,
                    Channel = channel,
                    RelatedOrderId = relatedOrderId,
                    RelatedQuotationId = relatedQuotationId,
                    Status = NotificationStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

                // Attempt to send the notification
                var success = await SendNotificationViaChannelAsync(notification);
                
                if (success)
                {
                    notification.Status = NotificationStatus.Sent;
                    notification.SentAt = DateTime.UtcNow;
                }
                else
                {
                    notification.Status = NotificationStatus.Failed;
                    notification.ErrorMessage = "Failed to send notification";
                }

                await _context.SaveChangesAsync();
                return notification;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification to customer {CustomerId}", customerId);
                throw;
            }
        }

        public async Task<Models.Notification> GetNotificationAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification == null)
            {
                throw new InvalidOperationException($"Notification with ID {notificationId} not found");
            }
            return notification;
        }

        public async Task<List<Models.Notification>> GetCustomerNotificationsAsync(int customerId)
        {
            return await _context.Notifications
                .Where(n => n.CustomerId == customerId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> RetryFailedNotificationAsync(int notificationId)
        {
            try
            {
                var notification = await GetNotificationAsync(notificationId);
                
                if (notification.Status != NotificationStatus.Failed)
                {
                    return false;
                }

                notification.RetryCount++;
                var success = await SendNotificationViaChannelAsync(notification);

                if (success)
                {
                    notification.Status = NotificationStatus.Sent;
                    notification.SentAt = DateTime.UtcNow;
                    notification.ErrorMessage = null;
                }
                else
                {
                    notification.ErrorMessage = $"Retry {notification.RetryCount} failed";
                }

                await _context.SaveChangesAsync();
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrying notification {NotificationId}", notificationId);
                return false;
            }
        }

        public async Task<List<Models.Notification>> GetFailedNotificationsAsync()
        {
            return await _context.Notifications
                .Where(n => n.Status == NotificationStatus.Failed)
                .OrderBy(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task SendOrderConfirmationAsync(int customerId, int orderId)
        {
            var subject = "Order Confirmation - GadgetHub";
            var message = $"Your order #{orderId} has been confirmed and is being processed. You will receive updates as your order progresses.";
            
            await SendNotificationAsync(customerId, subject, message, NotificationType.OrderConfirmation, NotificationChannel.Email, orderId);
        }

        public async Task SendOrderStatusUpdateAsync(int customerId, int orderId, string status)
        {
            var subject = "Order Status Update - GadgetHub";
            var message = $"Your order #{orderId} status has been updated to: {status}";
            
            await SendNotificationAsync(customerId, subject, message, NotificationType.OrderStatusUpdate, NotificationChannel.Email, orderId);
        }

        public async Task SendQuotationReceivedAsync(int customerId, int quotationId)
        {
            var subject = "Quotation Ready - GadgetHub";
            var message = $"We've received quotations from our distributors for your request #{quotationId}. Please review and place your order.";
            
            await SendNotificationAsync(customerId, subject, message, NotificationType.QuotationReceived, NotificationChannel.Email, relatedQuotationId: quotationId);
        }

        public async Task SendDeliveryUpdateAsync(int customerId, int orderId, string trackingInfo)
        {
            var subject = "Delivery Update - GadgetHub";
            var message = $"Your order #{orderId} is on its way! Tracking information: {trackingInfo}";
            
            await SendNotificationAsync(customerId, subject, message, NotificationType.DeliveryUpdate, NotificationChannel.Email, orderId);
        }

        private async Task<bool> SendNotificationViaChannelAsync(Models.Notification notification)
        {
            try
            {
                switch (notification.Channel)
                {
                    case NotificationChannel.Email:
                        return await SendEmailAsync(notification);
                    case NotificationChannel.SMS:
                        return await SendSMSAsync(notification);
                    case NotificationChannel.Push:
                        return await SendPushNotificationAsync(notification);
                    case NotificationChannel.InApp:
                        return await SendInAppNotificationAsync(notification);
                    default:
                        return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification via {Channel}", notification.Channel);
                return false;
            }
        }

        private async Task<bool> SendEmailAsync(Models.Notification notification)
        {
            // Simulate email sending
            await Task.Delay(500);
            
            _logger.LogInformation("Email sent to customer {CustomerId}: {Subject}", 
                notification.CustomerId, notification.Subject);
            
            // In real implementation, integrate with email service (SendGrid, AWS SES, etc.)
            return true;
        }

        private async Task<bool> SendSMSAsync(Models.Notification notification)
        {
            // Simulate SMS sending
            await Task.Delay(300);
            
            _logger.LogInformation("SMS sent to customer {CustomerId}: {Message}", 
                notification.CustomerId, notification.Message);
            
            // In real implementation, integrate with SMS service (Twilio, AWS SNS, etc.)
            return true;
        }

        private async Task<bool> SendPushNotificationAsync(Models.Notification notification)
        {
            // Simulate push notification sending
            await Task.Delay(200);
            
            _logger.LogInformation("Push notification sent to customer {CustomerId}: {Subject}", 
                notification.CustomerId, notification.Subject);
            
            // In real implementation, integrate with push service (Firebase, Azure Notification Hubs, etc.)
            return true;
        }

        private async Task<bool> SendInAppNotificationAsync(Models.Notification notification)
        {
            // In-app notifications are stored in database and retrieved by client
            await Task.Delay(100);
            
            _logger.LogInformation("In-app notification created for customer {CustomerId}: {Subject}", 
                notification.CustomerId, notification.Subject);
            
            return true;
        }
    }
}
