using Microsoft.AspNetCore.Mvc;
using GadgetHub.Notification.API.Services;
using GadgetHub.Notification.API.Models;

namespace GadgetHub.Notification.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationsController> _logger;

        public NotificationsController(INotificationService notificationService, ILogger<NotificationsController> logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        /// <summary>
        /// Send a notification to a customer
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Models.Notification>> SendNotification([FromBody] SendNotificationRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var notification = await _notificationService.SendNotificationAsync(
                    request.CustomerId,
                    request.Subject,
                    request.Message,
                    request.Type,
                    request.Channel,
                    request.RelatedOrderId,
                    request.RelatedQuotationId
                );

                return CreatedAtAction(nameof(GetNotification), new { id = notification.Id }, notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get notification by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Models.Notification>> GetNotification(int id)
        {
            try
            {
                var notification = await _notificationService.GetNotificationAsync(id);
                return Ok(notification);
            }
            catch (InvalidOperationException)
            {
                return NotFound($"Notification with ID {id} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notification {NotificationId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all notifications for a customer
        /// </summary>
        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<Models.Notification>>> GetCustomerNotifications(int customerId)
        {
            try
            {
                var notifications = await _notificationService.GetCustomerNotificationsAsync(customerId);
                return Ok(notifications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notifications for customer {CustomerId}", customerId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Retry a failed notification
        /// </summary>
        [HttpPost("{id}/retry")]
        public async Task<ActionResult<object>> RetryNotification(int id)
        {
            try
            {
                var success = await _notificationService.RetryFailedNotificationAsync(id);
                return Ok(new { Success = success, Message = success ? "Notification retried successfully" : "Failed to retry notification" });
            }
            catch (InvalidOperationException)
            {
                return NotFound($"Notification with ID {id} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrying notification {NotificationId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all failed notifications
        /// </summary>
        [HttpGet("failed")]
        public async Task<ActionResult<IEnumerable<Models.Notification>>> GetFailedNotifications()
        {
            try
            {
                var notifications = await _notificationService.GetFailedNotificationsAsync();
                return Ok(notifications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving failed notifications");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Send order confirmation notification
        /// </summary>
        [HttpPost("order-confirmation")]
        public async Task<ActionResult> SendOrderConfirmation([FromBody] OrderNotificationRequest request)
        {
            try
            {
                await _notificationService.SendOrderConfirmationAsync(request.CustomerId, request.OrderId);
                return Ok(new { Message = "Order confirmation sent successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending order confirmation");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Send order status update notification
        /// </summary>
        [HttpPost("order-status-update")]
        public async Task<ActionResult> SendOrderStatusUpdate([FromBody] OrderStatusNotificationRequest request)
        {
            try
            {
                await _notificationService.SendOrderStatusUpdateAsync(request.CustomerId, request.OrderId, request.Status);
                return Ok(new { Message = "Order status update sent successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending order status update");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Send quotation received notification
        /// </summary>
        [HttpPost("quotation-received")]
        public async Task<ActionResult> SendQuotationReceived([FromBody] QuotationNotificationRequest request)
        {
            try
            {
                await _notificationService.SendQuotationReceivedAsync(request.CustomerId, request.QuotationId);
                return Ok(new { Message = "Quotation received notification sent successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending quotation received notification");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Send delivery update notification
        /// </summary>
        [HttpPost("delivery-update")]
        public async Task<ActionResult> SendDeliveryUpdate([FromBody] DeliveryNotificationRequest request)
        {
            try
            {
                await _notificationService.SendDeliveryUpdateAsync(request.CustomerId, request.OrderId, request.TrackingInfo);
                return Ok(new { Message = "Delivery update sent successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending delivery update");
                return StatusCode(500, "Internal server error");
            }
        }
    }

    public class SendNotificationRequest
    {
        public int CustomerId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public NotificationChannel Channel { get; set; }
        public int? RelatedOrderId { get; set; }
        public int? RelatedQuotationId { get; set; }
    }

    public class OrderNotificationRequest
    {
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
    }

    public class OrderStatusNotificationRequest
    {
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class QuotationNotificationRequest
    {
        public int CustomerId { get; set; }
        public int QuotationId { get; set; }
    }

    public class DeliveryNotificationRequest
    {
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
        public string TrackingInfo { get; set; } = string.Empty;
    }
}
