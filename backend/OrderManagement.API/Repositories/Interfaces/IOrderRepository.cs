using OrderManagement.API.Models;

namespace OrderManagement.API.Repositories.Interfaces;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IEnumerable<Order>> GetOrdersWithCommentsAsync();
    Task<Order?> GetOrderWithCommentsAsync(Guid orderId);
    Task<IEnumerable<Order>> GetOrdersByUserAsync(string userId);
}
