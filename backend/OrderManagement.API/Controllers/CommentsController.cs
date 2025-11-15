using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.API.DTOs;
using OrderManagement.API.Services;
using System.Security.Claims;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ILogger<CommentsController> _logger;

    public CommentsController(ICommentService commentService, ILogger<CommentsController> logger)
    {
        _commentService = commentService;
        _logger = logger;
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) 
            ?? User.FindFirstValue("sub") 
            ?? "";
    }

    // GET: api/comments/order/{orderId}
    [HttpGet("order/{orderId}")]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsByOrderId(Guid orderId)
    {
        var comments = await _commentService.GetCommentsByOrderIdAsync(orderId);
        return Ok(comments);
    }

    // POST: api/comments
    [HttpPost]
    public async Task<ActionResult<CommentDto>> CreateComment([FromBody] CreateCommentDto createCommentDto)
    {
        var userId = GetCurrentUserId();
        var comment = await _commentService.CreateCommentAsync(createCommentDto, userId);
        return CreatedAtAction(nameof(GetCommentsByOrderId), new { orderId = comment.OrderId }, comment);
    }

    // DELETE: api/comments/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = "admin,supervisor")]
    public async Task<ActionResult> DeleteComment(Guid id)
    {
        var result = await _commentService.DeleteCommentAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
