using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GadgetHub.Quotation.API.Data;
using GadgetHub.Quotation.API.Services;
using GadgetHub.Shared.Models;
using GadgetHub.Shared.DTOs;

namespace GadgetHub.Quotation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuotationsController : ControllerBase
    {
        private readonly QuotationDbContext _context;
        private readonly IDistributorService _distributorService;
        private readonly ILogger<QuotationsController> _logger;

        public QuotationsController(
            QuotationDbContext context,
            IDistributorService distributorService,
            ILogger<QuotationsController> logger)
        {
            _context = context;
            _distributorService = distributorService;
            _logger = logger;
        }

        /// <summary>
        /// Create a new quotation request and get quotes from all distributors
        /// </summary>
        [HttpPost("request")]
        public async Task<ActionResult<QuotationResponseDto>> CreateQuotationRequest([FromBody] QuotationRequestDto requestDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Create quotation request
                var quotationRequest = new QuotationRequest
                {
                    CustomerId = requestDto.CustomerId,
                    Items = requestDto.Items.Select(item => new QuotationRequestItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    }).ToList(),
                    RequestedAt = DateTime.UtcNow,
                    Status = QuotationRequestStatus.Pending
                };

                _context.QuotationRequests.Add(quotationRequest);
                await _context.SaveChangesAsync();

                // Update status to in progress
                quotationRequest.Status = QuotationRequestStatus.InProgress;
                await _context.SaveChangesAsync();

                // Request quotations from all distributors
                var distributorQuotations = await _distributorService.RequestQuotationsFromAllAsync(quotationRequest);

                // Save quotations to database
                foreach (var quotation in distributorQuotations)
                {
                    quotation.QuotationRequestId = quotationRequest.Id;
                    _context.DistributorQuotations.Add(quotation);
                }

                quotationRequest.Status = QuotationRequestStatus.Completed;
                await _context.SaveChangesAsync();

                // Return response
                var response = new QuotationResponseDto
                {
                    Id = quotationRequest.Id,
                    CustomerId = quotationRequest.CustomerId,
                    Items = requestDto.Items,
                    RequestedAt = quotationRequest.RequestedAt,
                    Status = quotationRequest.Status.ToString(),
                    Quotations = distributorQuotations.Select(q => new DistributorQuotationDto
                    {
                        Id = q.Id,
                        DistributorName = q.DistributorName,
                        TotalAmount = q.TotalAmount,
                        EstimatedDeliveryDays = q.EstimatedDeliveryDays,
                        QuotedAt = q.QuotedAt,
                        ValidUntil = q.ValidUntil,
                        Status = q.Status.ToString(),
                        Items = q.Items.Select(item => new DistributorQuotationItemDto
                        {
                            ProductId = item.ProductId,
                            ProductName = $"Product {item.ProductId}", // Would fetch from Product Catalog Service
                            RequestedQuantity = item.RequestedQuantity,
                            AvailableQuantity = item.AvailableQuantity,
                            UnitPrice = item.UnitPrice,
                            TotalPrice = item.TotalPrice,
                            IsFullyAvailable = item.IsFullyAvailable
                        }).ToList()
                    }).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating quotation request");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get quotation request by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<QuotationResponseDto>> GetQuotationRequest(int id)
        {
            try
            {
                var quotationRequest = await _context.QuotationRequests
                    .Include(q => q.Items)
                    .Include(q => q.Quotations)
                        .ThenInclude(dq => dq.Items)
                    .FirstOrDefaultAsync(q => q.Id == id);

                if (quotationRequest == null)
                {
                    return NotFound($"Quotation request with ID {id} not found");
                }

                var response = new QuotationResponseDto
                {
                    Id = quotationRequest.Id,
                    CustomerId = quotationRequest.CustomerId,
                    Items = quotationRequest.Items.Select(item => new QuotationRequestItemDto
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    }).ToList(),
                    RequestedAt = quotationRequest.RequestedAt,
                    Status = quotationRequest.Status.ToString(),
                    Quotations = quotationRequest.Quotations.Select(q => new DistributorQuotationDto
                    {
                        Id = q.Id,
                        DistributorName = q.DistributorName,
                        TotalAmount = q.TotalAmount,
                        EstimatedDeliveryDays = q.EstimatedDeliveryDays,
                        QuotedAt = q.QuotedAt,
                        ValidUntil = q.ValidUntil,
                        Status = q.Status.ToString(),
                        Items = q.Items.Select(item => new DistributorQuotationItemDto
                        {
                            ProductId = item.ProductId,
                            ProductName = $"Product {item.ProductId}",
                            RequestedQuantity = item.RequestedQuantity,
                            AvailableQuantity = item.AvailableQuantity,
                            UnitPrice = item.UnitPrice,
                            TotalPrice = item.TotalPrice,
                            IsFullyAvailable = item.IsFullyAvailable
                        }).ToList()
                    }).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving quotation request {QuotationRequestId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get best quotation for a quotation request
        /// </summary>
        [HttpGet("{id}/best")]
        public async Task<ActionResult<DistributorQuotationDto>> GetBestQuotation(int id)
        {
            try
            {
                var quotationRequest = await _context.QuotationRequests
                    .Include(q => q.Quotations)
                        .ThenInclude(dq => dq.Items)
                    .FirstOrDefaultAsync(q => q.Id == id);

                if (quotationRequest == null)
                {
                    return NotFound($"Quotation request with ID {id} not found");
                }

                if (!quotationRequest.Quotations.Any())
                {
                    return NotFound("No quotations found for this request");
                }

                var bestQuotation = await _distributorService.GetBestQuotationAsync(quotationRequest.Quotations);

                var response = new DistributorQuotationDto
                {
                    Id = bestQuotation.Id,
                    DistributorName = bestQuotation.DistributorName,
                    TotalAmount = bestQuotation.TotalAmount,
                    EstimatedDeliveryDays = bestQuotation.EstimatedDeliveryDays,
                    QuotedAt = bestQuotation.QuotedAt,
                    ValidUntil = bestQuotation.ValidUntil,
                    Status = bestQuotation.Status.ToString(),
                    Items = bestQuotation.Items.Select(item => new DistributorQuotationItemDto
                    {
                        ProductId = item.ProductId,
                        ProductName = $"Product {item.ProductId}",
                        RequestedQuantity = item.RequestedQuantity,
                        AvailableQuantity = item.AvailableQuantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.TotalPrice,
                        IsFullyAvailable = item.IsFullyAvailable
                    }).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting best quotation for request {QuotationRequestId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all quotation requests for a customer
        /// </summary>
        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<QuotationResponseDto>>> GetCustomerQuotationRequests(int customerId)
        {
            try
            {
                var quotationRequests = await _context.QuotationRequests
                    .Include(q => q.Items)
                    .Include(q => q.Quotations)
                        .ThenInclude(dq => dq.Items)
                    .Where(q => q.CustomerId == customerId)
                    .OrderByDescending(q => q.RequestedAt)
                    .ToListAsync();

                var responses = quotationRequests.Select(quotationRequest => new QuotationResponseDto
                {
                    Id = quotationRequest.Id,
                    CustomerId = quotationRequest.CustomerId,
                    Items = quotationRequest.Items.Select(item => new QuotationRequestItemDto
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    }).ToList(),
                    RequestedAt = quotationRequest.RequestedAt,
                    Status = quotationRequest.Status.ToString(),
                    Quotations = quotationRequest.Quotations.Select(q => new DistributorQuotationDto
                    {
                        Id = q.Id,
                        DistributorName = q.DistributorName,
                        TotalAmount = q.TotalAmount,
                        EstimatedDeliveryDays = q.EstimatedDeliveryDays,
                        QuotedAt = q.QuotedAt,
                        ValidUntil = q.ValidUntil,
                        Status = q.Status.ToString(),
                        Items = q.Items.Select(item => new DistributorQuotationItemDto
                        {
                            ProductId = item.ProductId,
                            ProductName = $"Product {item.ProductId}",
                            RequestedQuantity = item.RequestedQuantity,
                            AvailableQuantity = item.AvailableQuantity,
                            UnitPrice = item.UnitPrice,
                            TotalPrice = item.TotalPrice,
                            IsFullyAvailable = item.IsFullyAvailable
                        }).ToList()
                    }).ToList()
                }).ToList();

                return Ok(responses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving quotation requests for customer {CustomerId}", customerId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Compare quotations for a quotation request
        /// </summary>
        [HttpGet("{id}/compare")]
        public async Task<ActionResult<object>> CompareQuotations(int id)
        {
            try
            {
                var quotationRequest = await _context.QuotationRequests
                    .Include(q => q.Quotations)
                        .ThenInclude(dq => dq.Items)
                    .FirstOrDefaultAsync(q => q.Id == id);

                if (quotationRequest == null)
                {
                    return NotFound($"Quotation request with ID {id} not found");
                }

                if (!quotationRequest.Quotations.Any())
                {
                    return NotFound("No quotations found for this request");
                }

                var comparison = new
                {
                    QuotationRequestId = id,
                    TotalQuotations = quotationRequest.Quotations.Count,
                    LowestPrice = quotationRequest.Quotations.Min(q => q.TotalAmount),
                    HighestPrice = quotationRequest.Quotations.Max(q => q.TotalAmount),
                    FastestDelivery = quotationRequest.Quotations.Min(q => q.EstimatedDeliveryDays),
                    SlowestDelivery = quotationRequest.Quotations.Max(q => q.EstimatedDeliveryDays),
                    FullyAvailableQuotations = quotationRequest.Quotations.Count(q => q.Items.All(item => item.IsFullyAvailable)),
                    Quotations = quotationRequest.Quotations.Select(q => new
                    {
                        Id = q.Id,
                        DistributorName = q.DistributorName,
                        TotalAmount = q.TotalAmount,
                        EstimatedDeliveryDays = q.EstimatedDeliveryDays,
                        FullyAvailable = q.Items.All(item => item.IsFullyAvailable),
                        AvailabilityPercentage = q.Items.Sum(item => Math.Min(item.AvailableQuantity, item.RequestedQuantity)) / 
                                               (double)q.Items.Sum(item => item.RequestedQuantity) * 100
                    }).OrderBy(q => q.TotalAmount)
                };

                return Ok(comparison);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error comparing quotations for request {QuotationRequestId}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
