using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kol.Entities
{
    [Table("Order")]
    public class Order
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? FulfilledAt { get; set; }

        [ForeignKey(nameof(Client))]
        [Column("ClientID")]
        public int ClientId { get; set; }

        [ForeignKey(nameof(Status))]
        [Column("StatusID")]
        public int StatusId { get; set; }

        public Client Client { get; set; } = null!;
        public Status Status { get; set; } = null!;
        public ICollection<ProductOrder> ProductOrder { get; set; } = null!;
    }
}
