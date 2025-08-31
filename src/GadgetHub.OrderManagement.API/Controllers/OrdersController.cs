using Microsoft.AspNetCore.Mvc;
using GadgetHub.OrderManagement.API.Services;
using GadgetHub.Shared.Models;
using GadgetHub.Shared.DTOs;

namespace GadgetHub.OrderManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        /// <summary>
        /// Create a new order from selected quotations
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var order = await _orderService.CreateOrderAsync(createOrderDto);
                var orderDto = MapToOrderDto(order);

                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, orderDto);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get order by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(int id)
        {
            try
            {
                var order = await _orderService.GetOrderAsync(id);
                var orderDto = MapToOrderDto(order);
                return Ok(orderDto);
            }
            catch (InvalidOperationException)
            {
                return NotFound($"Order with ID {id} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order {OrderId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all orders for a customer
        /// </summary>
        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetCustomerOrders(int customerId)
        {
            try
            {
                var orders = await _orderService.GetCustomerOrdersAsync(customerId);
                var orderDtos = orders.Select(MapToOrderDto);
                return Ok(orderDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders for customer {CustomerId}", customerId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update order status
        /// </summary>
        [HttpPut("{id}/status")]
        public async Task<ActionResult<OrderDto>> UpdateOrderStatus(int id, [FromBody] string status)
        {
            try
            {
                if (!Enum.TryParse<OrderStatus>(status, out var orderStatus))
                {
                    return BadRequest("Invalid order status");
                }

                var order = await _orderService.UpdateOrderStatusAsync(id, orderStatus);
                var orderDto = MapToOrderDto(order);
                return Ok(orderDto);
            }
            catch (InvalidOperationException)
            {
                return NotFound($"Order with ID {id} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order status for order {OrderId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Place order with distributors
        /// </summary>
        [HttpPost("{id}/place")]
        public async Task<ActionResult<OrderDto>> PlaceOrder(int id, [FromBody] int quotationId)
        {
            try
            {
                var distributorOrder = await _orderService.PlaceDistributorOrderAsync(id, quotationId);
                var order = await _orderService.GetOrderAsync(id);
                var orderDto = MapToOrderDto(order);
                return Ok(orderDto);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing order {OrderId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Cancel an order
        /// </summary>
        [HttpPost("{id}/cancel")]
        public async Task<ActionResult<OrderDto>> CancelOrder(int id)
        {
            try
            {
                var success = await _orderService.CancelOrderAsync(id);
                if (!success)
                {
                    return BadRequest("Order cannot be cancelled");
                }

                var order = await _orderService.GetOrderAsync(id);
                var orderDto = MapToOrderDto(order);
                return Ok(orderDto);
            }
            catch (InvalidOperationException)
            {
                return NotFound($"Order with ID {id} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling order {OrderId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update distributor order status (webhook endpoint for distributors)
        /// </summary>
        [HttpPut("distributor/{distributorOrderId}/status")]
        public async Task<ActionResult<DistributorOrderDto>> UpdateDistributorOrderStatus(
            int distributorOrderId, 
            [FromBody] OrderStatusUpdateDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var distributorOrder = await _orderService.UpdateDistributorOrderStatusAsync(distributorOrderId, updateDto);
                var distributorOrderDto = MapToDistributorOrderDto(distributorOrder);
                return Ok(distributorOrderDto);
            }
            catch (InvalidOperationException)
            {
                return NotFound($"Distributor order with ID {distributorOrderId} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating distributor order status for {DistributorOrderId}", distributorOrderId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get order tracking information
        /// </summary>
        [HttpGet("{id}/tracking")]
        public async Task<ActionResult<object>> GetOrderTracking(int id)
        {
            try
            {
                var order = await _orderService.GetOrderAsync(id);
                
                var tracking = new
                {
                    OrderId = order.Id,
                    Status = order.Status.ToString(),
                    OrderDate = order.OrderDate,
                    EstimatedDeliveryDate = order.EstimatedDeliveryDate,
                    TotalAmount = order.TotalAmount,
                    DistributorOrders = order.DistributorOrders.Select(d => new
                    {
                        Id = d.Id,
                        DistributorName = d.DistributorName,
                        DistributorOrderId = d.DistributorOrderId,
                        Status = d.Status.ToString(),
                        PlacedAt = d.PlacedAt,
                        ConfirmedAt = d.ConfirmedAt,
                        EstimatedDeliveryDays = d.EstimatedDeliveryDays,
                        Amount = d.Amount,
                        Items = d.Items.Select(item => new
                        {
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            TotalPrice = item.TotalPrice
                        })
                    })
                };

                return Ok(tracking);
            }
            catch (InvalidOperationException)
            {
                return NotFound($"Order with ID {id} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order tracking for {OrderId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        private OrderDto MapToOrderDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer?.FullName ?? "Unknown Customer",
                QuotationRequestId = order.QuotationRequestId,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                OrderDate = order.OrderDate,
                EstimatedDeliveryDate = order.EstimatedDeliveryDate,
                Items = order.Items.Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = $"Product {item.ProductId}", // Would fetch from Product Catalog Service
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice
                }).ToList(),
                DistributorOrders = order.DistributorOrders.Select(MapToDistributorOrderDto).ToList()
            };
        }

        private DistributorOrderDto MapToDistributorOrderDto(DistributorOrder distributorOrder)
        {
            return new DistributorOrderDto
            {
                Id = distributorOrder.Id,
                DistributorName = distributorOrder.DistributorName,
                DistributorOrderId = distributorOrder.DistributorOrderId,
                Amount = distributorOrder.Amount,
                Status = distributorOrder.Status.ToString(),
                PlacedAt = distributorOrder.PlacedAt,
                ConfirmedAt = distributorOrder.ConfirmedAt,
                EstimatedDeliveryDays = distributorOrder.EstimatedDeliveryDays,
                Items = distributorOrder.Items.Select(item => new DistributorOrderItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = $"Product {item.ProductId}",
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice
                }).ToList()
            };
        }
    }
}
