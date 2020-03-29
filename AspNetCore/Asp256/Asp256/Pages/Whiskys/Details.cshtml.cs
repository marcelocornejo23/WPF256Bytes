using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Asp256.Data;
using Asp256.Models.Whisky;

namespace Asp256.Pages.Whiskys
{
    public class DetailsModel : PageModel
    {
        private readonly Asp256.Data.ApplicationDbContext _context;

        public DetailsModel(Asp256.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Whisky Whisky { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Whisky = await _context.Whisky.FirstOrDefaultAsync(m => m.ID == id);

            if (Whisky == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
