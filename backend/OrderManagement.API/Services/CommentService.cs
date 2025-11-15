using AutoMapper;
using OrderManagement.API.DTOs;
using OrderManagement.API.Models;
using OrderManagement.API.Repositories.Interfaces;

namespace OrderManagement.API.Services;

public interface ICommentService
{
    Task<IEnumerable<CommentDto>> GetCommentsByOrderIdAsync(Guid orderId);
    Task<CommentDto> CreateCommentAsync(CreateCommentDto createCommentDto, string userId);
    Task<bool> DeleteCommentAsync(Guid id);
}

public class CommentService : ICommentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CommentService> _logger;

    public CommentService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CommentService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<CommentDto>> GetCommentsByOrderIdAsync(Guid orderId)
    {
        var comments = await _unitOfWork.Comments.GetCommentsByOrderIdAsync(orderId);
        return _mapper.Map<IEnumerable<CommentDto>>(comments);
    }

    public async Task<CommentDto> CreateCommentAsync(CreateCommentDto createCommentDto, string userId)
    {
        var comment = _mapper.Map<Comment>(createCommentDto);
        comment.Id = Guid.NewGuid();
        comment.CreateDate = DateTime.UtcNow;
        comment.AuthorUserId = userId;
        
        await _unitOfWork.Comments.AddAsync(comment);
        await _unitOfWork.SaveChangesAsync();
        
        _logger.LogInformation("Comment {CommentId} created by user {UserId} on order {OrderId}", 
            comment.Id, userId, createCommentDto.OrderId);
        
        return _mapper.Map<CommentDto>(comment);
    }

    public async Task<bool> DeleteCommentAsync(Guid id)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(id);
        if (comment == null)
            return false;

        await _unitOfWork.Comments.DeleteAsync(comment);
        await _unitOfWork.SaveChangesAsync();
        
        _logger.LogInformation("Comment {CommentId} deleted", id);
        
        return true;
    }
}
