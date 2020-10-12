using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebShop.Data.Models;
using WebShop.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WebShop.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _appDbContext;
        public ProductRepository(ApplicationDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public IEnumerable<Product> Products => _appDbContext.Products.Include(c => c.Category);

        public IEnumerable<Product> OnSaleProducts => _appDbContext.Products.Where(p => p.OnSale).Include(c => c.Category);
        public IEnumerable<Product> HighLightProducts => _appDbContext.Products.Where(p => p.HighLight).Include(c => c.Category);

        public Product GetProductById(int ProductId) => _appDbContext.Products.FirstOrDefault(p => p.ProductId == ProductId);
    }
}
