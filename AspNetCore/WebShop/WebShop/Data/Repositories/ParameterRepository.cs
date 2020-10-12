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
        private readonly ApplicationDbContext _appDbContext;
        public ParameterRepository(ApplicationDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public IEnumerable<Parameter> Parameters => _appDbContext.Parameters;
    }
}