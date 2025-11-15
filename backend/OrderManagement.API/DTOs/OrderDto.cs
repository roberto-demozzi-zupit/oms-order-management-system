namespace OrderManagement.API.DTOs;

public class OrderDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? AssignedToUserId { get; set; }
    public List<CommentDto> Comments { get; set; } = new();
}

public class CreateOrderDto
{
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
}

public class UpdateOrderDto
{
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Status { get; set; }
}

public class AssignOrderDto
{
    public string AssignedToUserId { get; set; } = string.Empty;
}

public class UpdateOrderStatusDto
{
    public string Status { get; set; } = string.Empty;
}
