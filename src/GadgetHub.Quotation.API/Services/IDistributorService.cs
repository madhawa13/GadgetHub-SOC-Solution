using GadgetHub.Shared.Models;

namespace GadgetHub.Quotation.API.Services
{
    public interface IDistributorService
    {
        Task<DistributorQuotation> RequestQuotationAsync(string distributorName, QuotationRequest request);
        Task<List<DistributorQuotation>> RequestQuotationsFromAllAsync(QuotationRequest request);
        Task<DistributorQuotation> GetBestQuotationAsync(List<DistributorQuotation> quotations);
        Task<List<DistributorQuotation>> GetOptimalQuotationCombinationAsync(List<DistributorQuotation> quotations);
    }
}
