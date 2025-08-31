using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Shared.Models
{
    public class DistributorQuotation
    {
        public int Id { get; set; }
        
        [Required]
        public int QuotationRequestId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string DistributorName { get; set; } = string.Empty;
        
        [Required]
        public List<DistributorQuotationItem> Items { get; set; } = new();
        
        public decimal TotalAmount { get; set; }
        
        public int EstimatedDeliveryDays { get; set; }
        
        public DateTime QuotedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime ValidUntil { get; set; }
        
        public DistributorQuotationStatus Status { get; set; } = DistributorQuotationStatus.Pending;
    }

    public class DistributorQuotationItem
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public int RequestedQuantity { get; set; }
        
        [Required]
        public int AvailableQuantity { get; set; }
        
        [Required]
        public decimal UnitPrice { get; set; }
        
        public decimal TotalPrice => AvailableQuantity * UnitPrice;
        
        public bool IsFullyAvailable => AvailableQuantity >= RequestedQuantity;
        
        public Product? Product { get; set; }
    }

    public enum DistributorQuotationStatus
    {
        Pending,
        Received,
        Expired,
        Selected,
        Rejected
    }

    public enum DistributorType
    {
        TechWorld,
        ElectroCom,
        GadgetCentral
    }
}
