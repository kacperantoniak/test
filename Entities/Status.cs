using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kol.Entities
{
    [Table("Status")]
    public class Status
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [MaxLength(50)]
        [Column("Nam")]
        public string Name { get; set; } = null!;

        public ICollection<Order> Orders { get; set; } = null!;
    }
}
