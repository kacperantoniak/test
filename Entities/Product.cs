using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kol.Entities
{
    [Table("Product")]
    public class Product
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; } = null!;
        [Column(TypeName = "numeric"), Precision(10, 2)]
        public double Price { get; set; }

        public ICollection<ProductOrder> ProductOrders { get; set; } = null!;
    }
}
