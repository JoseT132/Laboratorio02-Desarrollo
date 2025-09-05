using Microsoft.EntityFrameworkCore;
using FileDropApi.Models;

namespace FileDropApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<Item> Items => Set<Item>();
        public DbSet<Person> Persons => Set<Person>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Message =====
            modelBuilder.Entity<Message>(e =>
            {
                e.ToTable("Messages");
                e.HasKey(x => x.Id);
                e.Property(x => x.MessageText).IsRequired();
                e.Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // ===== Item =====
            modelBuilder.Entity<Item>(e =>
            {
                e.ToTable("Items");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).IsRequired().HasMaxLength(200);
                e.Property(x => x.Price).HasColumnType("decimal(18,2)");
                e.Property(x => x.IsActive).HasDefaultValue(true);
            });

            // ===== Person =====
            modelBuilder.Entity<Person>(e =>
            {
                e.ToTable("Persons");
                e.HasKey(x => x.Id);
                e.Property(x => x.FullName).IsRequired().HasMaxLength(200);
                e.Property(x => x.Email).HasMaxLength(200);
            });

            // ===== Order =====
            modelBuilder.Entity<Order>(e =>
            {
                e.ToTable("Orders");
                e.HasKey(x => x.Id);

                e.Property(x => x.Total).HasColumnType("decimal(18,2)");
                e.Property(x => x.OrderDate).HasDefaultValueSql("GETUTCDATE()");
                e.Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

                e.HasOne(x => x.Person)
                 .WithMany(p => p.Orders!)
                 .HasForeignKey(x => x.PersonId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== OrderDetail =====
            modelBuilder.Entity<OrderDetail>(e =>
            {
                e.ToTable("OrderDetails");
                e.HasKey(x => x.Id);

                e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
                e.Property(x => x.LineTotal).HasColumnType("decimal(18,2)");
                e.Property(x => x.Quantity).HasDefaultValue(1);

                e.HasOne(d => d.Order)
                 .WithMany(o => o.Details)
                 .HasForeignKey(d => d.OrderId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(d => d.Item)
                 .WithMany(i => i.OrderDetails!)
                 .HasForeignKey(d => d.ItemId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
