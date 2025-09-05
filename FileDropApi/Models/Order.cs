using System.ComponentModel.DataAnnotations.Schema;

namespace FileDropApi.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int PersonId { get; set; }

        
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        // Navegaciones
        public Person? Person { get; set; }
        public ICollection<OrderDetail> Details { get; set; } = new List<OrderDetail>();
    }
}
