using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace warehouse_manager.Server.Models;

[Table("stock_reservations")]
public class StockReservation
{
    [Key]
    [Column("reservation_id")]
    public int ReservationId { get; set; }

    [Column("order_id")]
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    [Column("product_id")]
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    [Column("quantity")]
    public int Quantity { get; set; }

    [Required, MaxLength(50)]
    [Column("status")]
    public string Status { get; set; } = "ACTIVE";

    [Column("expires_at")]
    public DateTime ExpiresAt { get; set; }
}