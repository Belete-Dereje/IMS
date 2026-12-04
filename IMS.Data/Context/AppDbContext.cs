using IMS.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace IMS.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => c.Name).IsUnique();
                entity.Property(c => c.Name).HasMaxLength(100).IsRequired();
            });

            // Supplier
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasIndex(s => s.SupplierCode).IsUnique();
                entity.Property(s => s.SupplierCode).HasMaxLength(50).IsRequired();
                entity.Property(s => s.SupplierName).HasMaxLength(150).IsRequired();
            });

            // Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.ProductCode).IsUnique();
                entity.Property(p => p.ProductCode).HasMaxLength(50).IsRequired();
                entity.Property(p => p.ProductName).HasMaxLength(150).IsRequired();
                entity.Property(p => p.Unit).HasMaxLength(30).IsRequired();

                entity.Property(p => p.PurchaseCost).HasPrecision(18, 2);
                entity.Property(p => p.SellingPrice).HasPrecision(18, 2);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Product_Quantity_NonNegative", "[Quantity] >= 0");
                    t.HasCheckConstraint("CK_Product_PurchaseCost_NonNegative", "[PurchaseCost] >= 0");
                    t.HasCheckConstraint("CK_Product_SellingPrice_NonNegative", "[SellingPrice] >= 0");
                    t.HasCheckConstraint("CK_Product_MinimumStock_NonNegative", "[MinimumStock] >= 0");
                });

                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Supplier)
                    .WithMany(s => s.Products)
                    .HasForeignKey(p => p.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // StockTransaction
            modelBuilder.Entity<StockTransaction>(entity =>
            {
                entity.Property(t => t.TransactionType).HasMaxLength(50).IsRequired();
                entity.Property(t => t.UnitPriceOrCost).HasPrecision(18, 2);
                entity.Property(t => t.Profit).HasPrecision(18, 2);

                entity.HasOne(t => t.Product)
                    .WithMany(p => p.StockTransactions)
                    .HasForeignKey(t => t.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Supplier)
                    .WithMany(s => s.StockTransactions)
                    .HasForeignKey(t => t.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.CreatedByUser)
                    .WithMany()
                    .HasForeignKey(t => t.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
                entity.Property(u => u.FullName).HasMaxLength(100).IsRequired();
                entity.Property(u => u.Role).HasMaxLength(30).IsRequired();
            });
        }
    }
}
