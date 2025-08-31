using Microsoft.EntityFrameworkCore;
using GadgetHub.OrderManagement.API.Data;
using GadgetHub.Shared.Models;
using GadgetHub.Shared.DTOs;

namespace GadgetHub.OrderManagement.API.Services
{
    public class OrderService : IOrderService
    {
        private readonly OrderDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<OrderService> _logger;
        private readonly IConfiguration _configuration;

        public OrderService(
            OrderDbContext context,
            IHttpClientFactory httpClientFactory,
            ILogger<OrderService> logger,
            IConfiguration configuration)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<Order> CreateOrderAsync(CreateOrderDto createOrderDto)
        {
            try
            {
                // Fetch quotation details from Quotation Service
                var quotationDetails = await GetQuotationDetailsAsync(createOrderDto.QuotationRequestId);
                if (quotationDetails == null)
                {
                    throw new InvalidOperationException("Quotation request not found");
                }

                // Get selected quotations
                var selectedQuotations = quotationDetails.Quotations
                    .Where(q => createOrderDto.SelectedQuotationIds.Contains(q.Id))
                    .ToList();

                if (!selectedQuotations.Any())
                {
                    throw new InvalidOperationException("No valid quotations selected");
                }

                // Create order
                var order = new Order
                {
                    CustomerId = createOrderDto.CustomerId,
                    QuotationRequestId = createOrderDto.QuotationRequestId,
                    Status = OrderStatus.Pending,
                    OrderDate = DateTime.UtcNow,
                    Items = new List<OrderItem>(),
                    DistributorOrders = new List<DistributorOrder>()
                };

                // Create order items and distributor orders
                foreach (var quotation in selectedQuotations)
                {
                    var distributorOrder = new DistributorOrder
                    {
                        DistributorName = quotation.DistributorName,
                        Status = DistributorOrderStatus.Pending,
                        PlacedAt = DateTime.UtcNow,
                        EstimatedDeliveryDays = quotation.EstimatedDeliveryDays,
                        Items = new List<DistributorOrderItem>()
                    };

                    foreach (var quotationItem in quotation.Items)
                    {
                        // Add to order items
                        var orderItem = order.Items.FirstOrDefault(oi => oi.ProductId == quotationItem.ProductId);
                        if (orderItem == null)
                        {
                            orderItem = new OrderItem
                            {
                                ProductId = quotationItem.ProductId,
                                Quantity = quotationItem.AvailableQuantity,
                                UnitPrice = quotationItem.UnitPrice
                            };
                            order.Items.Add(orderItem);
                        }
                        else
                        {
                            orderItem.Quantity += quotationItem.AvailableQuantity;
                        }

                        // Add to distributor order items
                        var distributorOrderItem = new DistributorOrderItem
                        {
                            ProductId = quotationItem.ProductId,
                            Quantity = quotationItem.AvailableQuantity,
                            UnitPrice = quotationItem.UnitPrice
                        };
                        distributorOrder.Items.Add(distributorOrderItem);
                    }

                    distributorOrder.Amount = distributorOrder.Items.Sum(item => item.TotalPrice);
                    order.DistributorOrders.Add(distributorOrder);
                }

                order.TotalAmount = order.Items.Sum(item => item.TotalPrice);

                // Calculate estimated delivery date (use the longest delivery time)
                var maxDeliveryDays = order.DistributorOrders.Max(d => d.EstimatedDeliveryDays);
                order.EstimatedDeliveryDate = DateTime.UtcNow.AddDays(maxDeliveryDays);

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                return order;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                throw;
            }
        }

        public async Task<Order> GetOrderAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .Include(o => o.DistributorOrders)
                    .ThenInclude(d => d.Items)
                .Include(o => o.Customer)
                    .ThenInclude(c => c.Address)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                throw new InvalidOperationException($"Order with ID {orderId} not found");
            }

            return order;
        }

        public async Task<List<Order>> GetCustomerOrdersAsync(int customerId)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .Include(o => o.DistributorOrders)
                    .ThenInclude(d => d.Items)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await GetOrderAsync(orderId);
            order.Status = status;
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<DistributorOrder> PlaceDistributorOrderAsync(int orderId, int quotationId)
        {
            try
            {
                var order = await GetOrderAsync(orderId);
                var distributorOrder = order.DistributorOrders.FirstOrDefault();

                if (distributorOrder == null)
                {
                    throw new InvalidOperationException("No distributor order found");
                }

                // Simulate placing order with distributor
                var distributorOrderId = await PlaceOrderWithDistributorAsync(distributorOrder);
                
                distributorOrder.DistributorOrderId = distributorOrderId;
                distributorOrder.Status = DistributorOrderStatus.Placed;
                distributorOrder.PlacedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return distributorOrder;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing distributor order");
                throw;
            }
        }

        public async Task<DistributorOrder> UpdateDistributorOrderStatusAsync(int distributorOrderId, OrderStatusUpdateDto updateDto)
        {
            var distributorOrder = await _context.DistributorOrders
                .Include(d => d.Items)
                .FirstOrDefaultAsync(d => d.Id == distributorOrderId);

            if (distributorOrder == null)
            {
                throw new InvalidOperationException($"Distributor order with ID {distributorOrderId} not found");
            }

            if (Enum.TryParse<DistributorOrderStatus>(updateDto.Status, out var status))
            {
                distributorOrder.Status = status;
            }

            if (!string.IsNullOrEmpty(updateDto.DistributorOrderId))
            {
                distributorOrder.DistributorOrderId = updateDto.DistributorOrderId;
            }

            if (updateDto.ConfirmedAt.HasValue)
            {
                distributorOrder.ConfirmedAt = updateDto.ConfirmedAt.Value;
            }

            if (updateDto.EstimatedDeliveryDays.HasValue)
            {
                distributorOrder.EstimatedDeliveryDays = updateDto.EstimatedDeliveryDays.Value;
            }

            await _context.SaveChangesAsync();

            // Update main order status based on distributor order statuses
            await UpdateMainOrderStatusAsync(distributorOrder.OrderId);

            return distributorOrder;
        }

        public async Task<bool> CancelOrderAsync(int orderId)
        {
            try
            {
                var order = await GetOrderAsync(orderId);

                if (order.Status == OrderStatus.Shipped || order.Status == OrderStatus.Delivered)
                {
                    return false; // Cannot cancel shipped or delivered orders
                }

                order.Status = OrderStatus.Cancelled;

                // Cancel all distributor orders
                foreach (var distributorOrder in order.DistributorOrders)
                {
                    distributorOrder.Status = DistributorOrderStatus.Cancelled;
                    
                    // Notify distributor about cancellation (simulate)
                    await CancelDistributorOrderAsync(distributorOrder);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling order {OrderId}", orderId);
                throw;
            }
        }

        private async Task<QuotationResponseDto?> GetQuotationDetailsAsync(int quotationRequestId)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var quotationServiceUrl = _configuration["ServiceEndpoints:QuotationService"] ?? "https://localhost:7001";
                
                var response = await httpClient.GetAsync($"{quotationServiceUrl}/api/quotations/{quotationRequestId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return System.Text.Json.JsonSerializer.Deserialize<QuotationResponseDto>(content, new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching quotation details for request {QuotationRequestId}", quotationRequestId);
                return null;
            }
        }

        private async Task<string> PlaceOrderWithDistributorAsync(DistributorOrder distributorOrder)
        {
            // Simulate API call to distributor
            await Task.Delay(1000);
            
            // Generate a mock distributor order ID
            var distributorOrderId = $"{distributorOrder.DistributorName.ToUpper()}-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
            
            _logger.LogInformation("Placed order {DistributorOrderId} with {DistributorName}", 
                distributorOrderId, distributorOrder.DistributorName);
            
            return distributorOrderId;
        }

        private async Task CancelDistributorOrderAsync(DistributorOrder distributorOrder)
        {
            // Simulate API call to cancel distributor order
            await Task.Delay(500);
            
            _logger.LogInformation("Cancelled distributor order {DistributorOrderId} with {DistributorName}", 
                distributorOrder.DistributorOrderId, distributorOrder.DistributorName);
        }

        private async Task UpdateMainOrderStatusAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.DistributorOrders)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return;

            var distributorStatuses = order.DistributorOrders.Select(d => d.Status).ToList();

            if (distributorStatuses.All(s => s == DistributorOrderStatus.Delivered))
            {
                order.Status = OrderStatus.Delivered;
            }
            else if (distributorStatuses.Any(s => s == DistributorOrderStatus.Shipped))
            {
                order.Status = OrderStatus.Shipped;
            }
            else if (distributorStatuses.All(s => s == DistributorOrderStatus.Confirmed))
            {
                order.Status = OrderStatus.Confirmed;
            }
            else if (distributorStatuses.Any(s => s == DistributorOrderStatus.Placed))
            {
                order.Status = OrderStatus.Processing;
            }
            else if (distributorStatuses.All(s => s == DistributorOrderStatus.Cancelled))
            {
                order.Status = OrderStatus.Cancelled;
            }
            else if (distributorStatuses.Any(s => s == DistributorOrderStatus.Failed))
            {
                order.Status = OrderStatus.Failed;
            }

            await _context.SaveChangesAsync();
        }
    }
}
