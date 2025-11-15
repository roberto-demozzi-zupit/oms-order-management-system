using System.ComponentModel.DataAnnotations;

namespace OrderManagement.API.Models;

public class Order
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; } = DateTime.UtcNow;

    public DateTime? DueDate { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "New";

    // Foreign Key to Keycloak User ID
    public string? AssignedToUserId { get; set; }

    // Navigation Property
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
