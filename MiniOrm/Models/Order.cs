using MiniOrm.Attributes;

namespace MiniOrm.Models;

[Table("orders")]
public class Order
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column("customer")]
    public string Customer { get; set; }

    [Column("total")]
    public decimal Total { get; set; }
}