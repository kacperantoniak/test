using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kol.Entities
{
    [Table("Product_Order")]
    [PrimaryKey(nameof(ProductId), nameof(OrderId))]
    public class ProductOrder
    {
        [Column("ProductID")]
        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }

        [Column("OrderID")]
        [ForeignKey(nameof(Order))]
        public int OrderId { get; set; }

        public int Amount { get; set; }

        public Product Product { get; set; } = null!;
        public Order Order { get; set; } = null!;
    }
}
