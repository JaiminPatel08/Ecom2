using Microsoft.EntityFrameworkCore;
using UrbanStore.Data.Entities;

namespace UrbanStore.Data
{
    public class UrbanStoreDbContext : DbContext
    {
        public UrbanStoreDbContext(DbContextOptions<UrbanStoreDbContext> options) : base(options) { }

        public DbSet<ProductEntity> Products { get; set; } = null!;

        public DbSet<CategoryEntity> Categories { get; set; } = null!;
        public DbSet<UserEntity> Users { get; set; } = null!;
        public DbSet<OrderEntity> Orders { get; set; } = null!;
        public DbSet<OrderItemEntity> OrderItems { get; set; } = null!;
        public DbSet<UserAddressEntity> UserAddresses { get; set; } = null!;
        public DbSet<ProductImageEntity> ProductImages { get; set; } = null!;
        public DbSet<ProductSpecificationEntity> ProductSpecifications { get; set; } = null!;
        public DbSet<WeeklyBestSellerEntity> WeeklyBestSellers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("store");

            modelBuilder.Entity<CategoryEntity>(entity =>
            {
                entity.ToTable("Categories");
                entity.HasKey(e => e.CategoryId);

                entity.Property(e => e.CategoryName)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("SYSUTCDATETIME()");
            });

            modelBuilder.Entity<ProductEntity>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(e => e.ProductId);

                entity.Property(e => e.ProductName)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.Price)
                      .HasPrecision(10, 2);

                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasOne(e => e.Category)
                      .WithMany()
                      .HasForeignKey(e => e.CategoryId);
            });

            modelBuilder.Entity<ProductImageEntity>(entity =>
            {
                entity.ToTable("ProductImages");
                entity.HasKey(e => e.ProductImageId);

                entity.Property(e => e.ImageUrl)
                      .IsRequired()
                      .HasMaxLength(1000);

                entity.Property(e => e.IsPrimary)
                      .HasDefaultValue(false);

                entity.HasOne(e => e.Product)
                      .WithMany(p => p.Images)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ProductSpecificationEntity>(entity =>
            {
                entity.ToTable("ProductSpecifications");
                entity.HasKey(e => e.SpecificationId);

                entity.Property(e => e.SpecKey).IsRequired().HasMaxLength(100);
                entity.Property(e => e.SpecValue).IsRequired().HasMaxLength(500);
                entity.Property(e => e.DisplayOrder).HasDefaultValue(0);


                entity.HasOne(e => e.Product)
                      .WithMany(p => p.Specifications)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<WeeklyBestSellerEntity>(entity =>
            {
                entity.ToTable("WeeklyBestSellers");
                entity.HasKey(e => e.WeeklyBestSellerId);

                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasOne(e => e.Product)
                      .WithMany()
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Restrict); // No Cascade Delete
            });
        }
    }
}