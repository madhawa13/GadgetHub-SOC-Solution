using GadgetHub.Shared.Models;
using GadgetHub.Shared.DTOs;

namespace GadgetHub.OrderManagement.API.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(CreateOrderDto createOrderDto);
        Task<Order> GetOrderAsync(int orderId);
        Task<List<Order>> GetCustomerOrdersAsync(int customerId);
        Task<Order> UpdateOrderStatusAsync(int orderId, OrderStatus status);
        Task<DistributorOrder> PlaceDistributorOrderAsync(int orderId, int quotationId);
        Task<DistributorOrder> UpdateDistributorOrderStatusAsync(int distributorOrderId, OrderStatusUpdateDto updateDto);
        Task<bool> CancelOrderAsync(int orderId);
    }
}
