using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using GadgetHub.Quotation.API.Services;
using GadgetHub.Shared.Models;

namespace GadgetHub.Tests.Unit.Services
{
    public class DistributorServiceTests
    {
        private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;
        private readonly Mock<ILogger<DistributorService>> _mockLogger;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly DistributorService _distributorService;

        public DistributorServiceTests()
        {
            _mockHttpClientFactory = new Mock<IHttpClientFactory>();
            _mockLogger = new Mock<ILogger<DistributorService>>();
            _mockConfiguration = new Mock<IConfiguration>();

            // Setup configuration
            _mockConfiguration.Setup(c => c["DistributorEndpoints:TechWorld"]).Returns("https://api.techworld.com");
            _mockConfiguration.Setup(c => c["DistributorEndpoints:ElectroCom"]).Returns("https://api.electrocom.com");
            _mockConfiguration.Setup(c => c["DistributorEndpoints:GadgetCentral"]).Returns("https://api.gadgetcentral.com");

            _distributorService = new DistributorService(_mockHttpClientFactory.Object, _mockLogger.Object, _mockConfiguration.Object);
        }

        [Fact]
        public async Task RequestQuotationAsync_ShouldReturnQuotation_WhenValidRequest()
        {
            // Arrange
            var request = new QuotationRequest
            {
                Id = 1,
                CustomerId = 1,
                Items = new List<QuotationRequestItem>
                {
                    new QuotationRequestItem { ProductId = 1, Quantity = 2 }
                }
            };

            // Act
            var result = await _distributorService.RequestQuotationAsync("TechWorld", request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("TechWorld", result.DistributorName);
            Assert.Equal(request.Id, result.QuotationRequestId);
            Assert.Single(result.Items);
            Assert.True(result.TotalAmount > 0);
        }

        [Fact]
        public async Task RequestQuotationsFromAllAsync_ShouldReturnMultipleQuotations()
        {
            // Arrange
            var request = new QuotationRequest
            {
                Id = 1,
                CustomerId = 1,
                Items = new List<QuotationRequestItem>
                {
                    new QuotationRequestItem { ProductId = 1, Quantity = 1 }
                }
            };

            // Act
            var results = await _distributorService.RequestQuotationsFromAllAsync(request);

            // Assert
            Assert.NotNull(results);
            Assert.Equal(3, results.Count); // Should have quotations from all 3 distributors
            Assert.Contains(results, q => q.DistributorName == "TechWorld");
            Assert.Contains(results, q => q.DistributorName == "ElectroCom");
            Assert.Contains(results, q => q.DistributorName == "GadgetCentral");
        }

        [Fact]
        public async Task GetBestQuotationAsync_ShouldReturnLowestPriceWithFullAvailability()
        {
            // Arrange
            var quotations = new List<DistributorQuotation>
            {
                new DistributorQuotation
                {
                    DistributorName = "TechWorld",
                    TotalAmount = 100m,
                    Items = new List<DistributorQuotationItem>
                    {
                        new DistributorQuotationItem { RequestedQuantity = 2, AvailableQuantity = 2, UnitPrice = 50m }
                    }
                },
                new DistributorQuotation
                {
                    DistributorName = "ElectroCom",
                    TotalAmount = 120m,
                    Items = new List<DistributorQuotationItem>
                    {
                        new DistributorQuotationItem { RequestedQuantity = 2, AvailableQuantity = 2, UnitPrice = 60m }
                    }
                }
            };

            // Act
            var result = await _distributorService.GetBestQuotationAsync(quotations);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("TechWorld", result.DistributorName);
            Assert.Equal(100m, result.TotalAmount);
        }

        [Fact]
        public async Task GetBestQuotationAsync_ShouldThrowException_WhenNoQuotationsProvided()
        {
            // Arrange
            var quotations = new List<DistributorQuotation>();

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _distributorService.GetBestQuotationAsync(quotations));
        }
    }
}
