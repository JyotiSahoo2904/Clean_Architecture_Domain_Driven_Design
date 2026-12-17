using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Product { get; set; }
        /*
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasKey(p => p.Id);

            // Seed data
            modelBuilder.Entity<Product>().HasData(
                new Product("Test Product 1", "Description 1", 19.99m) { Id = 1 },
                new Product("Test Product 2", "Description 2", 29.99m) { Id = 2 }
            );
        }
        */

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Product", "Production");
                entity.HasKey(product => product.Id);
                entity.Property(product => product.Id).HasColumnName("ProductID");
                entity.Property(product => product.Price).HasColumnName("ListPrice");
                entity.Ignore(product => product.Description);
            });
        }

    }
}
