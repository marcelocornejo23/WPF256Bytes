using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebShop.Models;
using WebShop.Data.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebShop.Data
{
    public class WebShopDbContext : IdentityDbContext<ApplicationUser>
    {
        public WebShopDbContext(DbContextOptions<WebShopDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.HasDefaultSchema("wsh");
            base.OnModelCreating(builder);
            builder.ApplyConfiguration(new CategoryEntityConfiguration("wsh"));
            builder.ApplyConfiguration(new ProductEntityConfiguration("wsh"));
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Parameter> Parameters { get; set; }
    }

    public class ProductEntityConfiguration : IEntityTypeConfiguration<Product>
    {
        private readonly string _schema;

        public ProductEntityConfiguration(string schema)
        {
            _schema = schema;
        }

        public void Configure(EntityTypeBuilder<Product> builder)
        {
            if (!String.IsNullOrWhiteSpace(_schema))
                builder.ToTable(nameof(WebShopDbContext.Products), _schema);

            builder.HasKey(product => product.ProductId);
        }
    }
    public class CategoryEntityConfiguration : IEntityTypeConfiguration<Category>
    {
        private readonly string _schema;

        public CategoryEntityConfiguration(string schema)
        {
            _schema = schema;
        }

        public void Configure(EntityTypeBuilder<Category> builder)
        {
            if (!String.IsNullOrWhiteSpace(_schema))
                builder.ToTable(nameof(WebShopDbContext.Categories), _schema);

            builder.HasKey(category => category.CategoryId);
        }
    }
}
