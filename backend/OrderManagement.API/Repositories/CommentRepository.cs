using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;
using OrderManagement.API.Repositories.Interfaces;

namespace OrderManagement.API.Repositories;

public class CommentRepository : GenericRepository<Comment>, ICommentRepository
{
    public CommentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Comment>> GetCommentsByOrderIdAsync(Guid orderId)
    {
        return await _context.Comments
            .Where(c => c.OrderId == orderId)
            .OrderBy(c => c.CreateDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(string userId)
    {
        return await _context.Comments
            .Where(c => c.AuthorUserId == userId)
            .OrderByDescending(c => c.CreateDate)
            .ToListAsync();
    }
}
