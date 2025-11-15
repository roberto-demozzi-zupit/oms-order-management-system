namespace OrderManagement.API.DTOs;

public class CommentDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public string AuthorUserId { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
}

public class CreateCommentDto
{
    public string Text { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
}
