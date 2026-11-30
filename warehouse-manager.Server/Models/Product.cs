using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace warehouse_manager.Server.Models;

[Table("products")]
public class Product
{
    [Key]
    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("supplier_id")]
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    [Required, MaxLength(100)]
    [Column("sku")]
    public string Sku { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("unit_price", TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [Column("physical_stock")]
    public int PhysicalStock { get; set; }

    [Column("reserved_stock")]
    public int ReservedStock { get; set; }

    [Column("min_stock_threshold")]
    public int MinStockThreshold { get; set; }

    [Column("reorder_quantity")]
    public int ReorderQuantity { get; set; }

    [NotMapped]
    public int AvailableStock => PhysicalStock - ReservedStock;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<StockReservation> StockReservations { get; set; } = new List<StockReservation>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}