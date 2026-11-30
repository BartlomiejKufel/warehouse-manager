using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace warehouse_manager.Server.Models;

[Table("users")]
public class User
{
    [Key]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required, MaxLength(255)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    [Column("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    [Column("role")]
    public string Role { get; set; } = "CLIENT";

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}