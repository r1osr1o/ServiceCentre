using Microsoft.EntityFrameworkCore;
using ServiceCenter.Models;

namespace ServiceCenter.Data
{
    public class ServiceCenterDbContext : DbContext
    {
        public ServiceCenterDbContext(DbContextOptions<ServiceCenterDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<SparePart> SpareParts { get; set; }
        public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }
        public DbSet<StockOperation> StockOperations { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Supply> Supplies { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ServicePrice> ServicePrices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Уникальные индексы
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            modelBuilder.Entity<SparePart>()
                .HasIndex(s => s.Article)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Creator)
                .WithMany(e => e.CreatedOrders)
                .HasForeignKey(o => o.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Engineer)
                .WithMany(e => e.AssignedOrders)
                .HasForeignKey(o => o.EngineerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Device)
                .WithMany(d => d.Orders)
                .HasForeignKey(o => o.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.SparePart)
                .WithMany(s => s.OrderItems)
                .HasForeignKey(oi => oi.SparePartId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderStatusHistory>()
                .HasOne(oh => oh.Order)
                .WithMany(o => o.StatusHistories)
                .HasForeignKey(oh => oh.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StockOperation>()
                .HasOne(so => so.SparePart)
                .WithMany(s => s.StockOperations)
                .HasForeignKey(so => so.SparePartId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockOperation>()
                .HasOne(so => so.Order)
                .WithMany(o => o.StockOperations)
                .HasForeignKey(so => so.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockOperation>()
                .HasOne(so => so.Employee)
                .WithMany(e => e.StockOperations)
                .HasForeignKey(so => so.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Supply>()
                .HasOne(s => s.Supplier)
                .WithMany(sp => sp.Supplies)
                .HasForeignKey(s => s.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Supply>()
                .HasOne(s => s.SparePart)
                .WithMany()
                .HasForeignKey(s => s.SparePartId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}