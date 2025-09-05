using System.ComponentModel.DataAnnotations.Schema;

namespace FileDropApi.Models
{
    public class OrderDetail
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public int ItemId { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal LineTotal { get; set; }

        // Navegaciones
        public Order? Order { get; set; }
        public Item? Item { get; set; }
    }
}
