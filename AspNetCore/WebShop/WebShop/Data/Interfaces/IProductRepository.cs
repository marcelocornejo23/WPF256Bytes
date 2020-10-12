using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebShop.Data.Models;

namespace WebShop.Data.Interfaces
{
    public interface IProductRepository
    {
        IEnumerable<Product> Products { get; }
        IEnumerable<Product> OnSaleProducts { get; }
        IEnumerable<Product> HighLightProducts { get; }
        Product GetProductById(int ProductId);
    }
}
