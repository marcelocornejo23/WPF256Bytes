using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Asp256.Data;
using Asp256.Models.Whisky;

namespace Asp256.Pages.Distilleries
{
    public class IndexModel : PageModel
    {
        private readonly Asp256.Data.ApplicationDbContext _context;

        public IndexModel(Asp256.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Distillery> Distillery { get;set; }

        public async Task OnGetAsync()
        {
            Distillery = await _context.Distilleries.ToListAsync();
        }
    }
}
