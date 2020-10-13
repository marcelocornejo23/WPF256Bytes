using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebShop.Data.Models;
using WebShop.Data.Interfaces;

namespace WebShop.Data.Repositories
{
    public class ParameterRepository : IParameterRepository
    {
        private readonly WebShopDbContext _appDbContext;
        public ParameterRepository(WebShopDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public IEnumerable<Parameter> Parameters => _appDbContext.Parameters;
    }
}