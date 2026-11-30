using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace warehouse_manager.Server.Models;

[Table("suppliers")]
public class Supplier
{
    [Key]
    [Column("supplier_id")]
    public int SupplierId { get; set; }

    [Required, MaxLength(255)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    [Column("nip")]
    public string Nip { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    [Column("contact_email")]
    public string ContactEmail { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}