using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Shared.DTOs
{
    public class QuotationRequestDto
    {
        [Required]
        public int CustomerId { get; set; }
        
        [Required]
        [MinLength(1)]
        public List<QuotationRequestItemDto> Items { get; set; } = new();
    }

    public class QuotationRequestItemDto
    {
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }

    public class QuotationResponseDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public List<QuotationRequestItemDto> Items { get; set; } = new();
        public DateTime RequestedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<DistributorQuotationDto> Quotations { get; set; } = new();
    }

    public class DistributorQuotationDto
    {
        public int Id { get; set; }
        public string DistributorName { get; set; } = string.Empty;
        public List<DistributorQuotationItemDto> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public int EstimatedDeliveryDays { get; set; }
        public DateTime QuotedAt { get; set; }
        public DateTime ValidUntil { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class DistributorQuotationItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int RequestedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsFullyAvailable { get; set; }
    }
}
