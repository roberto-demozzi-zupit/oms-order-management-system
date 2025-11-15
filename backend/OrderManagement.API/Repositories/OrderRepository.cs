using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;
using OrderManagement.API.Repositories.Interfaces;

namespace OrderManagement.API.Repositories;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Order>> GetOrdersWithCommentsAsync()
    {
        return await _context.Orders
            .Include(o => o.Comments)
            .OrderByDescending(o => o.CreateDate)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderWithCommentsAsync(Guid orderId)
    {
        return await _context.Orders
            .Include(o => o.Comments)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public async Task<IEnumerable<Order>> GetOrdersByUserAsync(string userId)
    {
        return await _context.Orders
            .Include(o => o.Comments)
            .Where(o => o.AssignedToUserId == userId)
            .OrderByDescending(o => o.CreateDate)
            .ToListAsync();
    }
}
