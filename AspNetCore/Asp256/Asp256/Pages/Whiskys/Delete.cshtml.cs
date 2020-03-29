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
    public class DeleteModel : PageModel
    {
        private readonly Asp256.Data.ApplicationDbContext _context;

        public DeleteModel(Asp256.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Whisky = await _context.Whisky.FindAsync(id);

            if (Whisky != null)
            {
                _context.Whisky.Remove(Whisky);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
