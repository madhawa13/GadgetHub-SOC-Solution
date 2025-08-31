using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Shared.Models
{
    public class QuotationRequest
    {
        public int Id { get; set; }
        
        [Required]
        public int CustomerId { get; set; }
        
        [Required]
        public List<QuotationRequestItem> Items { get; set; } = new();
        
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        
        public QuotationRequestStatus Status { get; set; } = QuotationRequestStatus.Pending;
        
        public List<DistributorQuotation> Quotations { get; set; } = new();
    }

    public class QuotationRequestItem
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        public Product? Product { get; set; }
    }

    public enum QuotationRequestStatus
    {
        Pending,
        InProgress,
        Completed,
        Failed
    }
}
