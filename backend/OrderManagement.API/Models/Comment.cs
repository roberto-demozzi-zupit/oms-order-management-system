using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagement.API.Models;

public class Comment
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Text { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; } = DateTime.UtcNow;

    // Foreign Key to the author (Keycloak User ID)
    [Required]
    public string AuthorUserId { get; set; } = string.Empty;

    // Foreign Key to the Order
    [Required]
    public Guid OrderId { get; set; }

    [ForeignKey(nameof(OrderId))]
    public Order? Order { get; set; }
}
