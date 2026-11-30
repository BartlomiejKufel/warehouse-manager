using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace warehouse_manager.Server.Models;

[Table("stock_movements")]
public class StockMovement
{
    [Key]
    [Column("movement_id")]
    public int MovementId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    [Column("user_id")]
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Column("supplier_id")]
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    [Column("order_id")]
    public int? OrderId { get; set; }
    public Order? Order { get; set; }

    [Required, MaxLength(50)]
    [Column("type")]
    public string Type { get; set; } = string.Empty; // RECEIPT | ISSUE | ADJUSTMENT

    [Column("quantity_change")]
    public int QuantityChange { get; set; }

    [Required, MaxLength(255)]
    [Column("reason")]
    public string Reason { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}