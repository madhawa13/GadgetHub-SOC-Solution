using GadgetHub.Shared.Models;

namespace GadgetHub.Quotation.API.Services
{
    public class DistributorService : IDistributorService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<DistributorService> _logger;
        private readonly Dictionary<string, string> _distributorEndpoints;

        public DistributorService(IHttpClientFactory httpClientFactory, ILogger<DistributorService> logger, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _distributorEndpoints = new Dictionary<string, string>
            {
                { "TechWorld", configuration["DistributorEndpoints:TechWorld"] ?? "https://api.techworld.com" },
                { "ElectroCom", configuration["DistributorEndpoints:ElectroCom"] ?? "https://api.electrocom.com" },
                { "GadgetCentral", configuration["DistributorEndpoints:GadgetCentral"] ?? "https://api.gadgetcentral.com" }
            };
        }

        public async Task<DistributorQuotation> RequestQuotationAsync(string distributorName, QuotationRequest request)
        {
            try
            {
                // For demo purposes, simulate distributor responses
                // In real implementation, this would make HTTP calls to actual distributor APIs
                return await SimulateDistributorQuotationAsync(distributorName, request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting quotation from {DistributorName}", distributorName);
                throw;
            }
        }

        public async Task<List<DistributorQuotation>> RequestQuotationsFromAllAsync(QuotationRequest request)
        {
            var quotationTasks = new List<Task<DistributorQuotation>>();

            foreach (var distributorName in _distributorEndpoints.Keys)
            {
                quotationTasks.Add(RequestQuotationAsync(distributorName, request));
            }

            try
            {
                var quotations = await Task.WhenAll(quotationTasks);
                return quotations.Where(q => q != null).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting quotations from all distributors");
                throw;
            }
        }

        public async Task<DistributorQuotation> GetBestQuotationAsync(List<DistributorQuotation> quotations)
        {
            if (!quotations.Any())
                throw new ArgumentException("No quotations provided");

            // Simple best quotation logic: lowest total price with full availability
            var fullyAvailableQuotations = quotations
                .Where(q => q.Items.All(item => item.IsFullyAvailable))
                .ToList();

            if (fullyAvailableQuotations.Any())
            {
                return fullyAvailableQuotations.OrderBy(q => q.TotalAmount).First();
            }

            // If no fully available quotation, return the one with highest availability percentage
            return quotations
                .OrderByDescending(q => q.Items.Sum(item => Math.Min(item.AvailableQuantity, item.RequestedQuantity)) / 
                                       (double)q.Items.Sum(item => item.RequestedQuantity))
                .ThenBy(q => q.TotalAmount)
                .First();
        }

        public async Task<List<DistributorQuotation>> GetOptimalQuotationCombinationAsync(List<DistributorQuotation> quotations)
        {
            // Advanced logic to combine quotations for optimal pricing and availability
            // For now, return the best single quotation
            var bestQuotation = await GetBestQuotationAsync(quotations);
            return new List<DistributorQuotation> { bestQuotation };
        }

        private async Task<DistributorQuotation> SimulateDistributorQuotationAsync(string distributorName, QuotationRequest request)
        {
            // Simulate network delay
            await Task.Delay(Random.Shared.Next(500, 2000));

            var quotation = new DistributorQuotation
            {
                QuotationRequestId = request.Id,
                DistributorName = distributorName,
                QuotedAt = DateTime.UtcNow,
                ValidUntil = DateTime.UtcNow.AddDays(7),
                Status = DistributorQuotationStatus.Received,
                Items = new List<DistributorQuotationItem>()
            };

            // Simulate different pricing and availability strategies per distributor
            var pricingMultiplier = distributorName switch
            {
                "TechWorld" => 0.95m, // Competitive pricing
                "ElectroCom" => 1.05m, // Premium pricing
                "GadgetCentral" => 1.0m, // Standard pricing
                _ => 1.0m
            };

            var availabilityRate = distributorName switch
            {
                "TechWorld" => 0.8, // 80% availability
                "ElectroCom" => 0.95, // 95% availability
                "GadgetCentral" => 0.9, // 90% availability
                _ => 0.8
            };

            foreach (var requestItem in request.Items)
            {
                var basePrice = GetSimulatedProductPrice(requestItem.ProductId);
                var unitPrice = basePrice * pricingMultiplier;
                var availableQuantity = Random.Shared.NextDouble() < availabilityRate 
                    ? requestItem.Quantity 
                    : Random.Shared.Next(0, requestItem.Quantity);

                var quotationItem = new DistributorQuotationItem
                {
                    ProductId = requestItem.ProductId,
                    RequestedQuantity = requestItem.Quantity,
                    AvailableQuantity = availableQuantity,
                    UnitPrice = unitPrice
                };

                quotation.Items.Add(quotationItem);
            }

            quotation.TotalAmount = quotation.Items.Sum(item => item.TotalPrice);
            quotation.EstimatedDeliveryDays = distributorName switch
            {
                "TechWorld" => Random.Shared.Next(3, 7),
                "ElectroCom" => Random.Shared.Next(1, 3),
                "GadgetCentral" => Random.Shared.Next(2, 5),
                _ => Random.Shared.Next(3, 7)
            };

            return quotation;
        }

        private decimal GetSimulatedProductPrice(int productId)
        {
            // Simulate base prices for products
            return productId switch
            {
                1 => 999.99m, // iPhone 15 Pro
                2 => 899.99m, // Samsung Galaxy S24
                3 => 1999.99m, // MacBook Pro 14"
                4 => 1299.99m, // Dell XPS 13
                5 => 249.99m, // AirPods Pro
                _ => 100.00m
            };
        }
    }
}
