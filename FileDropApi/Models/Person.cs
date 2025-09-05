namespace FileDropApi.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }

        // Navegación opcional
        public ICollection<Order>? Orders { get; set; }
    }
}
