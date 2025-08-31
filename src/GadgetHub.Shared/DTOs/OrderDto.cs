using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Shared.DTOs
{
    public class CreateOrderDto
    {
        [Required]
        public int CustomerId { get; set; }
        
        [Required]
        public int QuotationRequestId { get; set; }
        
        [Required]
        public List<int> SelectedQuotationIds { get; set; } = new();
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int QuotationRequestId { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }
        public List<DistributorOrderDto> DistributorOrders { get; set; } = new();
    }

    public class OrderItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class DistributorOrderDto
    {
        public int Id { get; set; }
        public string DistributorName { get; set; } = string.Empty;
        public string DistributorOrderId { get; set; } = string.Empty;
        public List<DistributorOrderItemDto> Items { get; set; } = new();
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime PlacedAt { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public int EstimatedDeliveryDays { get; set; }
    }

    public class DistributorOrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class OrderStatusUpdateDto
    {
        [Required]
        public int OrderId { get; set; }
        
        [Required]
        public string Status { get; set; } = string.Empty;
        
        public string? DistributorOrderId { get; set; }
        
        public DateTime? ConfirmedAt { get; set; }
        
        public int? EstimatedDeliveryDays { get; set; }
    }
}
