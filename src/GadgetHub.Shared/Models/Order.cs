using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Shared.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        [Required]
        public int CustomerId { get; set; }
        
        [Required]
        public int QuotationRequestId { get; set; }
        
        [Required]
        public List<OrderItem> Items { get; set; } = new();
        
        public decimal TotalAmount { get; set; }
        
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? EstimatedDeliveryDate { get; set; }
        
        public List<DistributorOrder> DistributorOrders { get; set; } = new();
        
        public Customer? Customer { get; set; }
    }

    public class OrderItem
    {
        public int Id { get; set; }
        
        [Required]
        public int OrderId { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public int Quantity { get; set; }
        
        [Required]
        public decimal UnitPrice { get; set; }
        
        public decimal TotalPrice => Quantity * UnitPrice;
        
        public Product? Product { get; set; }
    }

    public class DistributorOrder
    {
        public int Id { get; set; }
        
        [Required]
        public int OrderId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string DistributorName { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string DistributorOrderId { get; set; } = string.Empty;
        
        [Required]
        public List<DistributorOrderItem> Items { get; set; } = new();
        
        public decimal Amount { get; set; }
        
        public DistributorOrderStatus Status { get; set; } = DistributorOrderStatus.Pending;
        
        public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ConfirmedAt { get; set; }
        
        public int EstimatedDeliveryDays { get; set; }
    }

    public class DistributorOrderItem
    {
        public int Id { get; set; }
        
        [Required]
        public int DistributorOrderId { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public int Quantity { get; set; }
        
        [Required]
        public decimal UnitPrice { get; set; }
        
        public decimal TotalPrice => Quantity * UnitPrice;
        
        public Product? Product { get; set; }
    }

    public enum OrderStatus
    {
        Pending,
        Processing,
        Confirmed,
        Shipped,
        Delivered,
        Cancelled,
        Failed
    }

    public enum DistributorOrderStatus
    {
        Pending,
        Placed,
        Confirmed,
        Shipped,
        Delivered,
        Cancelled,
        Failed
    }
}
