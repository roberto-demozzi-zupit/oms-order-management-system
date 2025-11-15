using OrderManagement.API.Models;

namespace OrderManagement.API.Repositories.Interfaces;

public interface ICommentRepository : IGenericRepository<Comment>
{
    Task<IEnumerable<Comment>> GetCommentsByOrderIdAsync(Guid orderId);
    Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(string userId);
}
